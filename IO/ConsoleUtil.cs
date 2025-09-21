using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Threading;
using LocalAdmin.V2.IO.Logging;

namespace LocalAdmin.V2.IO;

public static class ConsoleUtil
{
    private static readonly char[] ToTrim = ['\n', '\r'];

    private static readonly Lock Lock = new();

    [field: AllowNull, MaybeNull]
    public static string LiveTimestampPadding => field ??= $"\n{new string(' ', GetLiveViewTimestamp().Length)} ";
    [field: AllowNull, MaybeNull]
    public static string LogsTimestampPadding => field ??= $"\n{new string(' ', GetLogsTimestamp().Length)} ";

    public static void Clear()
    {
        lock (Lock)
        {
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
                //Ignore
            }
        }
    }

    public static string GetLogsTimestamp()
    {
        DateTime now = Core.LocalAdmin.Configuration is { LaLogsUseUtc: true } ? DateTime.UtcNow : DateTime.Now;
        string format = Core.LocalAdmin.Configuration is { LaLogsUseZForUtc: true }
            ? "yyyy-MM-dd HH:mm:ss.fff zzz"
            : "yyyy-MM-dd HH:mm:ss.fff";

        return $"[{now.ToString(format, CultureInfo.InvariantCulture)}]";
    }

    public static string GetLiveViewTimestamp()
    {
        DateTime now = Core.LocalAdmin.Configuration is { LaLiveViewUseUtc: true } ? DateTime.UtcNow : DateTime.Now;
        string format = Core.LocalAdmin.Configuration?.LaLiveViewTimeFormat ?? "yyyy-MM-dd HH:mm:ss.fff";

        return $"[{now.ToString(format, CultureInfo.InvariantCulture)}]";
    }


    public static void Write(string content, ConsoleColor color = ConsoleColor.White, bool log = true, bool display = true, bool trimContent = true)
    {
        lock (Lock)
        {
            bool multiline = !Core.LocalAdmin.NoPadding && content.Contains('\n', StringComparison.Ordinal);

            if (trimContent)
                content = content.TrimStart().Trim(ToTrim);

            if (display)
            {
                try
                {
                    Console.ForegroundColor = color;
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }

                Console.Write($"{GetLiveViewTimestamp()} {(multiline ? content.Replace("\n", LiveTimestampPadding, StringComparison.Ordinal) : content)}");
                Console.ForegroundColor = ConsoleColor.White;
            }

            if (log)
                Logger.Log($"{GetLogsTimestamp()} {(multiline ? content.Replace("\n", LogsTimestampPadding, StringComparison.Ordinal) : content)}");
        }
    }

    public static void WriteLine(string content, ConsoleColor color = ConsoleColor.White, bool log = true, bool display = true, bool trimContent = true)
    {
        lock (Lock)
        {
            bool multiline = !Core.LocalAdmin.NoPadding && content.Contains('\n', StringComparison.Ordinal);

            if (trimContent)
                content = content.TrimStart().Trim(ToTrim);

            if (display)
            {
                try
                {
                    Console.ForegroundColor = color;
                }
                catch
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }

                ResetCurrentLine();

                Console.WriteLine($"{GetLiveViewTimestamp()} {(multiline ? content.Replace("\n", LiveTimestampPadding, StringComparison.Ordinal) : content)}");
                Console.ForegroundColor = ConsoleColor.White;

                if (Core.LocalAdmin.Configuration is { LaEnableNewCommandsInput: true })
                    WriteCommandsInput();
            }

            if (log)
                Logger.Log($"{GetLogsTimestamp()} {(multiline ? content.Replace("\n", LogsTimestampPadding, StringComparison.Ordinal) : content)}");
        }
    }

    public static void ResetCurrentLine()
    {
        lock (Lock)
        {
            Console.Write($"\r{new string(' ', Console.WindowWidth)}\r");
        }
    }

    internal static void WriteCommandsInput()
    {
        lock (Lock)
        {
            Console.Write(CommandsInput.IntroText);
            Console.Write(CommandsInput.CurrentInput);
        }
    }

    internal static void RemoveLastCharacter()
    {
        lock (Lock)
        {
            Console.Write("\b \b");
        }
    }

    internal static void WriteChar(char value)
    {
        lock (Lock)
        {
            Console.Write(value);
        }
    }
}