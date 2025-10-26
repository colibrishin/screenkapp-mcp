using System.ComponentModel;
using ModelContextProtocol.Server;
using System.Drawing.Imaging;
using System.IO.Compression;

namespace screenkapp_mcp;

[McpServerToolType]
public class ScreenKapp
{
    [McpServerTool, Description("Get the full screen. it will return the full screen byte array value that has been compressed in png.")]
    public static string GetFullscreen()
    {
        var fullShot = CaptureForWindows.GetFullScreenshot(ImageFormat.Png);
        var filePath = string.Empty;
        if (fullShot.Item2 is not null)
        {
            filePath = Path.Combine(Directory.GetCurrentDirectory(), "current.png");
            File.WriteAllBytes(filePath, fullShot.Item2.ToArray());
        }
        
        return $"{{format:{ImageFormat.Png},width:{fullShot.Item1?.Width},height:{fullShot.Item1?.Height},image_path:{filePath}}}";
    }

    [McpServerTool, Description("Get the screen with the exact match program title. it will return the program screen byte array value that has been compressed in png.")]
    public static string GetProgramScreen(string programTitle)
    {
        var targetProgram = CaptureForWindows.CaptureWindow(programTitle);
        var filePath = string.Empty;
        if (targetProgram.Item2 is not null)
        {
            filePath = Path.Combine(Directory.GetCurrentDirectory(), "current.png");
            File.WriteAllBytes(filePath, targetProgram.Item2.ToArray());
        }
        
        return $"{{program:\"{programTitle}\",format:{ImageFormat.Png},width:{targetProgram.Item1?.Width},height:{targetProgram.Item1?.Height},image_path:{filePath}}}";
    }
    
    [McpServerTool, Description("Get the currently running programs that can be captured. it will return the pairs of the program title and the program pid.")]
    public static string GetProgramTitles()
    {
        var windows = CaptureForWindows.GetOpenWindows();
        var lists = new string("");
        lists = windows.Aggregate(lists, (current, window) => current + $"{{\"{window.Value}\":\"{window.Key}\"}},");
        return $"""\[{lists}\]""";
    }
}