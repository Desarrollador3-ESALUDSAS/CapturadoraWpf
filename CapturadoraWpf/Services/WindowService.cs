using System.Runtime.InteropServices;
using System.Text;

public static class WindowService
{
    public static List<WindowInfo> GetOpenWindows()
    {
        var result = new List<WindowInfo>();

        EnumWindows((hWnd, lParam) =>
        {
            if (!IsWindowVisible(hWnd)) return true;

            var sb = new StringBuilder(256);
            GetWindowText(hWnd, sb, sb.Capacity);

            var title = sb.ToString();
            if (!string.IsNullOrWhiteSpace(title))
            {
                result.Add(new WindowInfo
                {
                    Handle = hWnd,
                    Title = title
                });
            }

            return true;
        }, IntPtr.Zero);

        return result;
    }

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
}
