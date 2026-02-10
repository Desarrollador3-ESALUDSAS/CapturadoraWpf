using OpenCvSharp;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

public class WindowCaptureSource : ICaptureSource
{
    private readonly IntPtr _hwnd;
    private CaptureRegion? _region;


    public WindowCaptureSource(IntPtr hwnd, CaptureRegion? region)
    {
        _hwnd = hwnd;
        _region = region;
    }

    public void SetRegion(CaptureRegion? region) => _region = region;

    public bool Start(out string? errorMessage)
    {
        errorMessage = null;
        return true;
    }
    public void Stop() { }
    public void Dispose() { }

    public BitmapSource? CaptureFrame()
    {
        if (!IsWindow(_hwnd)) return null;

        Bitmap? rawBmp = null;
        Bitmap? croppedBmp = null;

        try
        {
            rawBmp = CaptureWindowRaw(_hwnd);
            if (rawBmp == null) return null;

            croppedBmp = ApplyCrop(rawBmp);

            return ConvertToBitmapSource(croppedBmp);
        }
        finally
        {
            rawBmp?.Dispose();
            if (!ReferenceEquals(rawBmp, croppedBmp))
            {
                croppedBmp?.Dispose();
            }
        }
    }

    private Bitmap? CaptureWindowRaw(IntPtr hwnd)
    {
        if (!GetWindowRect(hwnd, out RECT rect)) return null;

        int width = rect.Right - rect.Left;
        int height = rect.Bottom - rect.Top;
        if (width <= 0 || height <= 0) return null;

        var bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);

        using (var g = Graphics.FromImage(bmp))
        {
            IntPtr hdcDest = g.GetHdc();
            IntPtr hdcSrc = GetWindowDC(hwnd);

            BitBlt(
                hdcDest, 0, 0, width, height,
                hdcSrc, 0, 0,
                CopyPixelOperation.SourceCopy | CopyPixelOperation.CaptureBlt
            );

            ReleaseDC(hwnd, hdcSrc);
            g.ReleaseHdc(hdcDest);
        }

        return bmp;
    }

    private Bitmap ApplyCrop(Bitmap source)
    {
        if (_region == null || _region.Width <= 0 || _region.Height <= 0)
            return source;

        int x = Math.Clamp(_region.OffsetX, 0, source.Width);
        int y = Math.Clamp(_region.OffsetY, 0, source.Height);
        int w = Math.Min(_region.Width, source.Width - x);
        int h = Math.Min(_region.Height, source.Height - y);

        if (w <= 0 || h <= 0) return source;

        return source.Clone(new Rectangle(x, y, w, h), source.PixelFormat);
    }


    private BitmapSource ConvertToBitmapSource(Bitmap bmp)
    {
        IntPtr hBitmap = bmp.GetHbitmap();
        try
        {
            var src = Imaging.CreateBitmapSourceFromHBitmap(
                hBitmap,
                IntPtr.Zero,
                Int32Rect.Empty,
                BitmapSizeOptions.FromEmptyOptions());

            src.Freeze();
            return src;
        }
        finally
        {
            DeleteObject(hBitmap);
        }
    }


    [DllImport("user32.dll")]
    static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint flags);

    [DllImport("user32.dll")]
    static extern bool GetClientRect(IntPtr hWnd, out RECT rect);

    [DllImport("user32.dll")]
    static extern bool IsWindow(IntPtr hWnd);

    [DllImport("gdi32.dll")]
    static extern bool DeleteObject(IntPtr hObject);

    [DllImport("user32.dll")]
    static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);

    [DllImport("user32.dll")]
    static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);

    [DllImport("user32.dll")]
    static extern IntPtr GetWindowDC(IntPtr hwnd);

    [DllImport("user32.dll")]
    static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);

    [DllImport("gdi32.dll")]
    static extern bool BitBlt(
        IntPtr hdcDest,
        int xDest, int yDest, int wDest, int hDest,
        IntPtr hdcSrc,
        int xSrc, int ySrc,
        CopyPixelOperation rop);


    struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    struct POINT
    {
        public int X;
        public int Y;
    }

}
