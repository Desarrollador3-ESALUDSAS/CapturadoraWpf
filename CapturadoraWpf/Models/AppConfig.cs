public class AppConfig
{
    public CaptureConfig Capture { get; set; } = new();
    public DatabaseConfig Database { get; set; } = new();
    public GeneralConfig General { get; set; } = new();
}

public class CaptureConfig
{
    public string Source { get; set; } = "Camera";
    public int CameraIndex { get; set; } = 0;
    public string WindowTitle { get; set; } = "";

    public CaptureRegion? Region { get; set; } 
}



public class WindowConfig
{
    public string WindowTitle { get; set; } = "";
}

public class DatabaseConfig
{
    public string Server { get; set; } = "";
    public string User { get; set; } = "";
    public string Password { get; set; } = "";
    public string Database { get; set; } = "";
}

public class GeneralConfig
{
    public string ImagesPath { get; set; } = "";
}
