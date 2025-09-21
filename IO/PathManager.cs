using System;
using System.IO;

namespace LocalAdmin.V2.IO;

public static class PathManager
{
    public static string GameUserDataDir { get; }
    public static string ConfigDir { get; }
    public static string InternalJsonDataPath { get; }
    public static string LaLogsDir { get; internal set; }
    public static string GameLogsDir { get; internal set; }
    public static string CurrectConfigPath { get; internal set; }
    public static string GlobalConfigPath { get; }
    public static string StartupArgsPath { get; }
    public static string HosterPolicyPath { get;  }

    public static bool ConfigPathOverriden { get; internal set; }

    static PathManager()
    {
        bool configDirOverride = ProcessHostPolicy();

        GameUserDataDir = configDirOverride ? @"AppData\" : $@"{GetSpecialFolder()}SCP Secret Laboratory\";

        ConfigDir = $@"{GameUserDataDir}config\";

        InternalJsonDataPath = $"{ConfigDir}localadmin_internal_data.json";

        LaLogsDir = $@"{GameUserDataDir}LocalAdminLogs\%PORT%\";
        GameLogsDir = $@"{GameUserDataDir}ServerLogs\%PORT%\";
        CurrectConfigPath = $@"{ConfigDir}%PORT%\config_localadmin.txt";

        GlobalConfigPath = $"{ConfigDir}config_localadmin_global.txt";
        StartupArgsPath = $"{ConfigDir}laargs.txt";
        HosterPolicyPath = "hoster_policy.txt";
    }

    internal static bool CorrectPathFound { get; private set; }

    internal static string GetLaLogsDir(ushort port) => LaLogsDir.Replace("%PORT%", port.ToString());
    internal static string GetGameLogsDir(ushort port) => GameLogsDir.Replace("%PORT%", port.ToString());
    internal static string GetConfigPath(ushort port) => CurrectConfigPath.Replace("%PORT%", port.ToString());


    private static string GetSpecialFolder()
    {
        try
        {
            string path = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            if (!string.IsNullOrWhiteSpace(path))
            {
                CorrectPathFound = true;
                return path + '\\';
            }

            path = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            if (!string.IsNullOrWhiteSpace(path))
            {
                CorrectPathFound = true;

                if (OperatingSystem.IsLinux())
                    return $@"{path}\.config\";

                if (OperatingSystem.IsWindows())
                    return $@"{path}\AppData\Roaming\";

                ConsoleUtil.WriteLine("Failed to get special folder path - unsupported platform!", ConsoleColor.Red);
                throw new PlatformNotSupportedException();
            }

            CorrectPathFound = false;
            ConsoleUtil.WriteLine("Failed to get special folder path - it's always null or empty!", ConsoleColor.Red);

            return string.Empty;
        }
        catch (Exception e)
        {
            CorrectPathFound = false;
            ConsoleUtil.WriteLine($"Failed to get special folder path! Exception: {e.Message}", ConsoleColor.Red);

            throw;
        }
    }

    private static bool ProcessHostPolicy()
    {
        try
        {
            if (!File.Exists(HosterPolicyPath))
                return false;

            string[] lines = File.ReadAllLines(HosterPolicyPath);

            foreach (string l in lines)
            {
                if (!l.Contains("gamedir_for_configs: true", StringComparison.OrdinalIgnoreCase))
                    continue;

                ConsoleUtil.WriteLine("Applied policy: gamedir_for_configs: true", ConsoleColor.Gray);
                return true;
            }
        }
        catch (Exception e)
        {
            ConsoleUtil.WriteLine($"Failed to process {HosterPolicyPath} file: {e.Message}", ConsoleColor.Red);
        }
        return false;
    }
}