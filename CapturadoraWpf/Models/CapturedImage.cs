using System.Windows.Media.Imaging;

public class CapturedImage
{
    public Guid Id { get; } = Guid.NewGuid();
    public string FilePath { get; set; } = "";
    public BitmapImage? Preview { get; set; }
    public DateTime CapturedAt { get; set; }
    public bool IsChecked { get; set; }
}
