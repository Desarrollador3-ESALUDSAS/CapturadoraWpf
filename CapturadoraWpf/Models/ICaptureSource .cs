using System.Windows.Media.Imaging;

public interface ICaptureSource : IDisposable
{
    BitmapSource? CaptureFrame();
    bool Start(out string? errorMessage);
    void Stop();
}
