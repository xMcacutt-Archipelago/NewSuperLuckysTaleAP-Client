using System.IO;
using BepInEx.Logging;

namespace NewSuperLuckysTale_APClient;

public class Logger
{
    static string LogPath;

    public static void Init()
    {
        LogPath = Path.Combine(PluginMain.ModPath, "aplog.txt");
        if (File.Exists(LogPath))
            File.Delete(LogPath);
        File.Create(LogPath);
    }

    private static void Log(LogLevel level, string message)
    {
        PluginMain.logger.Log(level, message);
        File.AppendAllText(LogPath, $"[{level,-7}]: {message}\n");
    }
    
    public static void LogError(string message) => Log(LogLevel.Error, message);

    public static void LogWarning(string message) => Log(LogLevel.Warning, message);

    public static void LogInfo(string message) => Log(LogLevel.Info, message);
}