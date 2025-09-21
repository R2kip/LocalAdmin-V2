using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using LocalAdmin.V2.Commands.Meta;
using LocalAdmin.V2.IO;

namespace LocalAdmin.V2.Commands;

internal sealed class ResaveCommand() : CommandBase("resave", "Resaves the LocalAdmin configuration file.")
{
    internal override ValueTask Execute(string[] arguments)
    {
        string configPath = PathManager.GetConfigPath(Core.LocalAdmin.GamePort);

        try
        {
            if (Core.LocalAdmin.Configuration == null)
            {
                ConsoleUtil.WriteLine("Failed to resave config - Configuration is null.", ConsoleColor.Yellow);
                return ValueTask.CompletedTask;
            }

            File.WriteAllText(configPath, Core.LocalAdmin.Configuration.SerializeConfig(), Encoding.UTF8);
            ConsoleUtil.WriteLine("LocalAdmin config has been resaved!", ConsoleColor.DarkGreen);
        }
        catch (Exception e)
        {
            ConsoleUtil.WriteLine("Failed to resave LocalAdmin config file!", ConsoleColor.Yellow);
            ConsoleUtil.WriteLine($"Path: {configPath}", ConsoleColor.Yellow);
            ConsoleUtil.WriteLine($"Exception: {e.Message}", ConsoleColor.Yellow);
        }
        return ValueTask.CompletedTask;
    }
}