using DirectShowLib;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Forms;
using DirectShowLib;
using MessageBox = System.Windows.MessageBox;

namespace CapturadoraWpf
{
    public partial class ConfigWindow : Window
    {
        private AppConfig _config;

        public record CameraInfo(int Index, string Name);

        public ConfigWindow()
        {
            InitializeComponent();

            _config = ConfigService.Load();

            LoadCaptureTab();
            LoadDatabaseTab();
            LoadGeneralTab();
        }

        private void LoadCaptureTab()
        {
            var cameras = GetAvailableCameras();
            CamerasCombo.ItemsSource = cameras;

            if (_config.Capture.CameraIndex >= 0)
            {
                CamerasCombo.SelectedItem =
                    cameras.FirstOrDefault(c => c.Index == _config.Capture.CameraIndex);
            }

            WindowsCombo.ItemsSource = WindowService.GetOpenWindows();

            if (_config.Capture.Source == "Window")
            {
                WindowRadio.IsChecked = true;
                WindowsCombo.IsEnabled = true;

                if (!string.IsNullOrWhiteSpace(_config.Capture.WindowTitle))
                {
                    WindowsCombo.SelectedItem =
                        WindowsCombo.Items
                            .Cast<WindowInfo>()
                            .FirstOrDefault(w => w.Title == _config.Capture.WindowTitle);
                }
            }
            else
            {
                CameraRadio.IsChecked = true;
                WindowsCombo.IsEnabled = false;
            }
        }


        private void CaptureSourceChanged(object sender, RoutedEventArgs e)
        {
            WindowsCombo.IsEnabled = WindowRadio.IsChecked == true;
        }

        private void LoadDatabaseTab()
        {
            DbServer.Text = _config.Database.Server;
            DbUser.Text = _config.Database.User;
            DbPassword.Password = _config.Database.Password;
            DbName.Text = _config.Database.Database;
        }


        private void LoadGeneralTab()
        {
            ImagesPath.Text = _config.General.ImagesPath;
        }


        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _config.Capture.Source =
                CameraRadio.IsChecked == true ? "Camera" : "Window";

            if (_config.Capture.Source == "Window"
                && WindowsCombo.SelectedItem is WindowInfo win)
            {
                _config.Capture.WindowTitle = win.Title;
            }
            else
            {
                _config.Capture.WindowTitle = string.Empty;
            }

            if (CameraRadio.IsChecked == true &&
                CamerasCombo.SelectedItem is CameraInfo cam)
            {
                _config.Capture.CameraIndex = cam.Index;
            }


            _config.Database.Server = DbServer.Text;
            _config.Database.User = DbUser.Text;
            _config.Database.Password = DbPassword.Password;
            _config.Database.Database = DbName.Text;

            _config.General.ImagesPath = ImagesPath.Text;

            ConfigService.Save(_config);
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BrowseImagesPath_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new FolderBrowserDialog();

            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                ImagesPath.Text = dlg.SelectedPath;
            }
        }

        private void TestDbConnection_Click(object sender, RoutedEventArgs e)
        {
            var server = DbServer.Text;
            var user = DbUser.Text;
            var password = DbPassword.Password;
            var database = DbName.Text;

            if (string.IsNullOrWhiteSpace(server) ||
                string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(database))
            {
                MessageBox.Show(
                    "Debe completar servidor, usuario y base de datos.",
                    "Datos incompletos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var connectionString =
                $"Data Source={server};" +
                $"Initial Catalog={database};" +
                $"User ID={user};" +
                $"Password={password};" +
                $"TrustServerCertificate=True;";

            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                MessageBox.Show(
                    "Conexión exitosa a la base de datos.",
                    "OK",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudo conectar a la base de datos:\n\n{ex.Message}",
                    "Error de conexión",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private List<CameraInfo> GetAvailableCameras()
        {
            var list = new List<CameraInfo>();

            var devices = DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice);

            for (int i = 0; i < devices.Length; i++)
            {
                list.Add(new CameraInfo(i, devices[i].Name));
            }

            return list;
        }

        public static List<CameraInfo> GetCamerasWithNames()
        {
            var list = new List<CameraInfo>();
            var devices = DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice);

            for (int i = 0; i < devices.Length; i++)
            {
                list.Add(new CameraInfo(i, devices[i].Name));
            }

            return list;
        }
    }
}
