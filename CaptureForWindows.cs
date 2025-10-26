using System.Drawing.Imaging;
using System.Text;

namespace screenkapp_mcp;

public static class CaptureForWindows
{
    public static Tuple<Rectangle?, MemoryStream?> GetFullScreenshot(ImageFormat format)
    {
        var bounds = Screen.PrimaryScreen?.Bounds;
        var memoryStream = new MemoryStream();

        if (bounds is null) return new Tuple<Rectangle?, MemoryStream?>(null, memoryStream);
        
        using var bitmap = new Bitmap(bounds.Value.Width, bounds.Value.Height);
        using var graphics = Graphics.FromImage(bitmap);
            
        graphics.CopyFromScreen(Point.Empty, Point.Empty, bounds.Value.Size);
        bitmap.Save(memoryStream, format);
            
        return new Tuple<Rectangle?, MemoryStream?>(bounds, memoryStream);
    }

    public static Dictionary<IntPtr, string> GetOpenWindows()
    {
        var windowHandlesAndTitles = new Dictionary<IntPtr, string>();

        // Start the enumeration process by calling EnumWindows.
        Native.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
        {
            // Filter out invisible windows and windows with no title.
            if (!Native.IsWindowVisible(hWnd)) return true;
            var length = Native.GetWindowTextLength(hWnd);
            if (length <= 0) return true;
                
            var stringBuilder = new StringBuilder(length + 1);
            Native.GetWindowText(hWnd, stringBuilder, stringBuilder.Capacity);
            var windowTitle = stringBuilder.ToString();

            // Only add windows with a non-empty title.
            if (!string.IsNullOrEmpty(windowTitle))
            {
                windowHandlesAndTitles.Add(hWnd, windowTitle);
            }
            // Return true to continue the enumeration
            return true;
        }, IntPtr.Zero);

        return windowHandlesAndTitles;
    }
    
    public static Tuple<Rectangle?, MemoryStream?> CaptureWindow(string windowTitle)
    {
        // 1. Find the window handle by its title.
        var handle = Native.FindWindow(null, windowTitle);

        if (handle == IntPtr.Zero)
        {
            return  new Tuple<Rectangle?, MemoryStream?>(null, null);
        }

        // 2. Get the dimensions of the window.
        var rect = new Native.RECT();
        Native.GetWindowRect(handle, ref rect);
        int width = rect.right - rect.left;
        int height = rect.bottom - rect.top;

        // 3. Create a bitmap to hold the screenshot.
        var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);

        // 4. Create a Graphics object from the bitmap and copy the window content.
        using Graphics graphics = Graphics.FromImage(bitmap);
        graphics.CopyFromScreen(
            rect.left,
            rect.top,
            0, 0,
            new Size(width, height),
            CopyPixelOperation.SourceCopy
        );
        
        var memoryStream = new MemoryStream();
        bitmap.Save(memoryStream, ImageFormat.Png);

        var converted = Rectangle.Empty;
        converted.Width = rect.right - rect.left;
        converted.Height = rect.bottom - rect.top;
        converted.Location = new Point(rect.left, rect.top);
        converted.Size = new Size(rect.right - rect.left, rect.bottom - rect.top);

        return new Tuple<Rectangle?, MemoryStream?>(converted, memoryStream);
    }
}