using CapturadoraWpf.Services;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MessageBox = System.Windows.MessageBox;

namespace CapturadoraWpf
{
    public partial class MainWindow : System.Windows.Window
    {
        private DispatcherTimer? _captureTimer;

        private ICaptureSource? _captureSource;

        private ObservableCollection<CapturedImage> _captures = new();

        private System.Windows.Point _startPoint;

        private bool _panning;
        private System.Windows.Point _panStart;

        private bool _isLive = false;

        private readonly string _tempDir =
            Path.Combine(
                Path.GetTempPath(),
                "CapturadoraWpf",
                Guid.NewGuid().ToString()
            );

        public MainWindow()
        {
            InitializeComponent();

            Directory.CreateDirectory(_tempDir);

            CapturedList.ItemsSource = _captures;
            LoadCaptureFromConfig();

            UpdateLiveUI();
        }

        private void CaptureFrame(object? sender, EventArgs e)
        {
            var frame = _captureSource?.CaptureFrame();
            if (frame != null)
                PreviewImage.Source = frame;
        }


        private void Live_Click(object sender, MouseButtonEventArgs e)
        {
            CaptureSnapshot();
        }


        private void DeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            var toDelete = _captures.Where(c => c.IsChecked).ToList();
            if (!toDelete.Any())
            {
                MessageBox.Show("No hay imágenes seleccionadas para eliminar.");
                return;
            }

            if (MessageBox.Show($"¿Eliminar {toDelete.Count} imagen(es)?", "Confirmar",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            foreach (var img in toDelete)
            {
                _captures.Remove(img);
                img.Preview = null;

                try
                {
                    if (!string.IsNullOrWhiteSpace(img.FilePath)
                        && File.Exists(img.FilePath)
                        && img.FilePath.StartsWith(_tempDir, StringComparison.OrdinalIgnoreCase))
                    {
                        File.Delete(img.FilePath);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"No se pudo borrar:\n{img.FilePath}\n\n{ex.Message}",
                        "Error borrando", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ShowCameraError(string? message)
        {
            MessageBox.Show(
                message ?? "No se pudo acceder a la cámara.",
                "Error de cámara",
                MessageBoxButton.OK,
                MessageBoxImage.Warning
            );
        }

        private void SaveSelected_Click(object sender, RoutedEventArgs e)
        {
            var selected = _captures.Where(c => c.IsChecked).ToList();

            if (!selected.Any())
            {
                MessageBox.Show(
                    "No hay imágenes seleccionadas para almacenar.",
                    "Almacenar imágenes",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            var config = ConfigService.Load();

            if (string.IsNullOrWhiteSpace(config.General.ImagesPath))
            {
                MessageBox.Show(
                    "No se ha configurado la ruta para almacenar imágenes.",
                    "Configuración requerida",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var historia = long.Parse(HistoriaText.Text);
            var historiaTmp = long.Parse(HistoriaTempText.Text);
            var amsion = long.Parse(AmsionText.Text);
            var pcte = long.Parse(PacienteText.Text);

            var folderName = BuildFolderName();
            var finalDir = Path.Combine(config.General.ImagesPath, folderName);
            Directory.CreateDirectory(finalDir);

            var db = new DatabaseImageService(config.Database);

            int okBoth = 0;
            int okDisk = 0;
            int okDb = 0;
            int failed = 0;

            foreach (var img in selected)
            {
                bool savedDisk = false;
                bool savedDb = false;
                string diskPath = "";

                try
                {
                    var finalPath = Path.Combine(finalDir, Path.GetFileName(img.FilePath));
                    File.Copy(img.FilePath, finalPath, true);
                    savedDisk = true;
                }
                catch { }

                try
                {
                    var bytes = File.ReadAllBytes(img.FilePath);
                    db.AddImagen(bytes, historia, historiaTmp, amsion, pcte);
                    savedDb = db.EstadoAlmacenamiento;
                }
                catch { }

                if (savedDisk && savedDb) okBoth++;
                else if (savedDisk) okDisk++;
                else if (savedDb) okDb++;
                else failed++;
            }

            var msg = "";

            if (okBoth > 0)
                msg += $"{okBoth} imagen(es) almacenadas en DISCO y BASE DE DATOS\n";

            if (okDisk > 0)
                msg += $"{okDisk} imagen(es) almacenadas SOLO en DISCO\n";

            if (okDb > 0)
                msg += $"{okDb} imagen(es) almacenadas SOLO en BASE DE DATOS\n";

            if (failed > 0)
                msg += $"{failed} imagen(es) NO se pudieron almacenar\n";

            MessageBox.Show(
                msg,
                "Resultado del almacenamiento",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }


        private void StartLive(ICaptureSource source)
        {
            _captureSource = source;

            if (!_captureSource.Start(out var error))
            {
                ShowCameraError(error);
                _captureSource.Dispose();
                _captureSource = null;
                return;
            }

            if (_captureTimer == null)
            {
                _captureTimer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(33)
                };
            }

            _captureTimer.Tick -= CaptureFrame;
            _captureTimer.Tick += CaptureFrame;
            _captureTimer.Start();
        }



        private void OpenConfig_Click(object sender, RoutedEventArgs e)
        {
            var win = new ConfigWindow { Owner = this };
            win.ShowDialog();
            LoadCaptureFromConfig();
        }


        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            var assemblyVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;

            string versionString = assemblyVersion != null
                ? $"{assemblyVersion.Major}.{assemblyVersion.Minor}.{assemblyVersion.Build}"
                : "1.0.0";

            System.Windows.MessageBox.Show(
                "Capturadora de Ventanas\n\n" +
                $"Versión: {versionString}\n\n" +
                "Desarrollado por: Bryan Steven Gaitan Echeverry\n" +
                "Correo: bgaitan@esaludsas.com.co\n\n" +
                "ESALUD SAS 2026\n",
                "Acerca de",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void CaptureSnapshot_Click(object sender, RoutedEventArgs e)
        {
            CaptureSnapshot();
        }

        private static void SaveJpeg(BitmapSource bitmap, string path)
        {
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read);
            var encoder = new JpegBitmapEncoder { QualityLevel = 90 };
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            encoder.Save(fs);
        }

        private void CaptureSnapshot()
        {
            if (!_isLive)
            {
                MessageBox.Show(
                    "Debe iniciar el Live antes de capturar.",
                    "Live no activo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var frame = _captureSource?.CaptureFrame();
            if (frame == null) return;

            var fileName = $"{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid()}.jpg";
            var path = Path.Combine(_tempDir, fileName);

            SaveJpeg(frame, path);

            _captures.Add(new CapturedImage
            {
                FilePath = path,
                Preview = LoadThumbnailNoLock(path),
                CapturedAt = DateTime.Now
            });
        }


        private void StartLive_Click(object sender, RoutedEventArgs e)
        {
            // Por seguridad, limpia TODO antes
            StopLiveInternal();

            _isLive = LoadCaptureFromConfig();

            if (!_isLive)
            {
                MessageBox.Show(
                    "No se pudo iniciar el Live. Revise la configuración.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }

            UpdateLiveUI();
        }



        private void StopLive_Click(object sender, RoutedEventArgs e)
        {
            StopLiveInternal();
            _isLive = false;
            UpdateLiveUI();
        }

        private void UpdateLiveUI()
        {
            // Overlay global (bloquea todo)
            NoLiveOverlay.Visibility = _isLive
                ? Visibility.Collapsed
                : Visibility.Visible;

            // Overlay SOLO del preview
            CaptureOverlay.Visibility = _isLive
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void CaptureOverlay_Click(object sender, MouseButtonEventArgs e)
        {
            if (!_isLive) return;
            CaptureSnapshot();
        }


        private bool LoadCaptureFromConfig()
        {
            var config = ConfigService.Load();

            if (config.Capture.Source == "Camera")
            {
                StartLive(new CameraCaptureSource(config.Capture.CameraIndex));
                return true;
            }

            if (config.Capture.Source == "Window"
                && !string.IsNullOrWhiteSpace(config.Capture.WindowTitle))
            {
                var win = WindowService.GetOpenWindows()
                    .FirstOrDefault(w => w.Title == config.Capture.WindowTitle);

                if (win != null)
                {
                    var src = new WindowCaptureSource(win.Handle, config.Capture.Region);
                    if (!src.Start(out var err))
                        return false;

                    StartLive(src);
                    return true;
                }
            }

            return false;
        }


        private void SelectAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var img in _captures)
                img.IsChecked = true;

            CapturedList.Items.Refresh();
        }


        private void ImportImages_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new System.Windows.Forms.OpenFileDialog
            {
                Title = "Importar imágenes",
                Filter = "Imágenes (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp",
                Multiselect = true
            };

            if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                return;

            if (dialog.FileNames.Length > 1000)
            {
                System.Windows.MessageBox.Show(
                    "Puede importar como máximo 1000 imágenes a la vez.",
                    "Límite excedido",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            foreach (var file in dialog.FileNames)
            {
                var tempPath = Path.Combine(_tempDir, Path.GetFileName(file));
                File.Copy(file, tempPath, true);

                _captures.Add(new CapturedImage
                {
                    FilePath = tempPath,
                    Preview = LoadThumbnailNoLock(tempPath),
                    CapturedAt = DateTime.Now,
                    IsChecked = false
                });
            }
        }

        private void Logo_Click(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show(
                "Capturador de imágenes eSalud\nVersión 1.0",
                "Acerca de",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        public void ApplyCliArguments(string[] args)
        {
            // Esperamos: /1 /2 /3 /4
            if (args.Length < 4)
                return;

            PacienteText.Text = CleanArg(args[3]);
            HistoriaText.Text = CleanArg(args[0]);
            HistoriaTempText.Text = CleanArg(args[1]);
            AmsionText.Text = CleanArg(args[2]);
        }


        private static string CleanArg(string arg)
        {
            return arg.TrimStart('/', '-');
        }


        private string BuildFolderName()
        {
            return $"{PacienteText.Text}_{HistoriaText.Text}_{HistoriaTempText.Text}_{AmsionText.Text}";
        }


        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            try
            {
                if (Directory.Exists(_tempDir))
                    Directory.Delete(_tempDir, true);
            }
            catch { }
        }

        private static BitmapImage LoadThumbnailNoLock(string path, int decodePixelWidth = 160)
        {
            var bytes = File.ReadAllBytes(path);

            var bitmap = new BitmapImage();
            using (var ms = new MemoryStream(bytes))
            {
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.DecodePixelWidth = decodePixelWidth;
                bitmap.StreamSource = ms;
                bitmap.EndInit();
            }
            bitmap.Freeze();
            return bitmap;
        }


        private void Preview_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (PreviewImage.Source is not BitmapSource bmp) return;

            double oldZoom = ZoomTransform.ScaleX;
            double factor = e.Delta > 0 ? 1.1 : 0.9;

            double newZoom = Math.Clamp(oldZoom * factor, 0.2, 6);
            if (Math.Abs(newZoom - oldZoom) < 0.0001) return;

            var mouse = e.GetPosition(PreviewHost);

            var (left, top, _, _, _) = GetImageDrawInfo(bmp);
            double relX = mouse.X - left;
            double relY = mouse.Y - top;

            ZoomTransform.ScaleX = newZoom;
            ZoomTransform.ScaleY = newZoom;

            var (left2, top2, _, _, _) = GetImageDrawInfo(bmp);

            PanTransform.X += (left2 - left);
            PanTransform.Y += (top2 - top);

            ClampPan();
            SaveRegionFromView();
            e.Handled = true;
        }

        private void Preview_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            _panning = true;
            _panStart = e.GetPosition(PreviewHost);
            PreviewHost.CaptureMouse();
        }

        private void Preview_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _panning = false;
            PreviewHost.ReleaseMouseCapture();
            ClampPan();
            SaveRegionFromView();
        }

        private void Preview_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
        {
            if (!_panning) return;

            var pos = e.GetPosition(PreviewHost);
            var dx = pos.X - _panStart.X;
            var dy = pos.Y - _panStart.Y;

            PanTransform.X += dx;
            PanTransform.Y += dy;

            ClampPan();
            _panStart = pos;
        }

        private void Overlay_Click(object sender, MouseButtonEventArgs e)
        {
            if (!_isLive)
            {
                MessageBox.Show(
                    "Debe iniciar el Live antes de capturar.",
                    "Live no activo",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            CaptureSnapshot();
        }


        private void SaveRegionFromView()
        {
            if (PreviewImage.Source is not BitmapSource bmp)
                return;

            var (left, top, drawW, drawH, scale) = GetImageDrawInfo(bmp);

            double hostW = PreviewHost.ActualWidth;
            double hostH = PreviewHost.ActualHeight;

            // Área visible en coordenadas del bitmap real
            double visibleLeft = Math.Max(0, -left);
            double visibleTop = Math.Max(0, -top);

            double visibleRight = Math.Min(drawW, hostW - left);
            double visibleBottom = Math.Min(drawH, hostH - top);

            double visibleW = Math.Max(0, visibleRight - visibleLeft);
            double visibleH = Math.Max(0, visibleBottom - visibleTop);

            if (visibleW <= 0 || visibleH <= 0)
                return;

            // Convertir a coordenadas del bitmap real
            int offsetX = (int)Math.Round(visibleLeft / scale);
            int offsetY = (int)Math.Round(visibleTop / scale);
            int width = (int)Math.Round(visibleW / scale);
            int height = (int)Math.Round(visibleH / scale);

            var region = new CaptureRegion
            {
                OffsetX = offsetX,
                OffsetY = offsetY,
                Width = Math.Min(width, bmp.PixelWidth - offsetX),
                Height = Math.Min(height, bmp.PixelHeight - offsetY)
            };

            var config = ConfigService.Load();
            config.Capture.Region = region;
            ConfigService.Save(config);

            if (_captureSource is WindowCaptureSource wsrc)
                wsrc.SetRegion(region);
        }



        private void ClampPan()
        {
            if (PreviewImage.Source is not BitmapSource bmp) return;

            var (left, top, drawW, drawH, _) = GetImageDrawInfo(bmp);

            double hostW = PreviewHost.ActualWidth;
            double hostH = PreviewHost.ActualHeight;

            // Si cabe completa, no permitas pan (evita desaparecer)
            if (drawW <= hostW) PanTransform.X = 0;
            else
            {
                double minX = (hostW - drawW) / 2.0;
                double maxX = -minX;
                PanTransform.X = Math.Clamp(PanTransform.X, minX, maxX);
            }

            if (drawH <= hostH) PanTransform.Y = 0;
            else
            {
                double minY = (hostH - drawH) / 2.0;
                double maxY = -minY;
                PanTransform.Y = Math.Clamp(PanTransform.Y, minY, maxY);
            }
        }



        private (double left, double top, double drawW, double drawH, double scale) GetImageDrawInfo(BitmapSource bmp)
        {
            double hostW = PreviewHost.ActualWidth;
            double hostH = PreviewHost.ActualHeight;

            if (hostW <= 1 || hostH <= 1) return (0, 0, 0, 0, 1);

            // scale base (Uniform) + zoom
            double baseScale = Math.Min(hostW / bmp.PixelWidth, hostH / bmp.PixelHeight);
            double zoom = ZoomTransform.ScaleX;

            double scale = baseScale * zoom;

            double drawW = bmp.PixelWidth * scale;
            double drawH = bmp.PixelHeight * scale;

            // centrado + pan
            double left = (hostW - drawW) / 2.0 + PanTransform.X;
            double top = (hostH - drawH) / 2.0 + PanTransform.Y;

            return (left, top, drawW, drawH, scale);
        }

        private void ResetView_Click(object sender, RoutedEventArgs e)
        {
            // 1. Reset visual
            ZoomTransform.ScaleX = 1;
            ZoomTransform.ScaleY = 1;
            PanTransform.X = 0;
            PanTransform.Y = 0;

            // 2. Reset lógico: ventana completa
            var config = ConfigService.Load();
            config.Capture.Region = null;
            ConfigService.Save(config);

            // 3. Aplicar inmediatamente al source activo
            if (_captureSource is WindowCaptureSource wsrc)
                wsrc.SetRegion(null);
        }

        private void StopLiveInternal()
        {
            // 1. Timer
            if (_captureTimer != null)
            {
                _captureTimer.Tick -= CaptureFrame;
                _captureTimer.Stop();
            }

            // 2. Source
            if (_captureSource != null)
            {
                try
                {
                    _captureSource.Stop();
                    _captureSource.Dispose();
                }
                catch { }
            }

            _captureSource = null;
            PreviewImage.Source = null;
        }



        private void Preview_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ResetView_Click(sender, e);
        }
    }
}
