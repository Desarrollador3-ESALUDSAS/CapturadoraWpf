using OpenCvSharp;
using OpenCvSharp.WpfExtensions;
using System;
using System.Windows.Media.Imaging;

public class CameraCaptureSource : ICaptureSource
{
    private VideoCapture _capture;
    private Mat _frame;
    private readonly int _cameraIndex;

    public CameraCaptureSource(int cameraIndex = 0)
    {
        _cameraIndex = cameraIndex;
    }

    public bool Start(out string? errorMessage)
    {
        errorMessage = null;

        try
        {
            _capture = new VideoCapture(_cameraIndex, VideoCaptureAPIs.DSHOW);
            _frame = new Mat();

            using (Mat temp = new Mat())
            {
                _capture.Read(temp);
            }

            if (!_capture.IsOpened())
            {
                errorMessage =
                    "No se pudo abrir la cámara.\n" +
                    "Verifique:\n" +
                    "• Que esté conectada\n" +
                    "• Que no esté en uso\n" +
                    "• Permisos de Windows\n";
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            errorMessage = $"Error al iniciar la cámara:\n{ex.Message}";
            return false;
        }
    }


    public BitmapSource? CaptureFrame()
    {
        if (_capture == null || !_capture.IsOpened())
            return null;

        _capture.Read(_frame);

        if (_frame.Empty())
            return null;

        return _frame.ToBitmapSource();
    }

    public void Stop()
    {
        _frame?.Dispose();
        _capture?.Release();
        _capture?.Dispose();
    }

    public void Dispose()
    {
        Stop();
    }
}
