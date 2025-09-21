using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace LocalAdmin.V2.IO;

using LocalAdmin = Core.LocalAdmin;

internal static class CommandsInput
{
    internal const string IntroText = "> ";
    internal const int IntroLength = 2;

    private const int HistorySize = 15;

    private static readonly ConcurrentQueue<string> CommandsQueue = new();
    private static readonly List<string> CommandsHistory = [];
    private static readonly Lock Lock = new();

    public static IReadOnlyList<string> History => CommandsHistory;

    public static string CurrentInput
    {
        get
        {
            lock (Lock)
            {
                return field;
            }
        }
        private set;
    }

    private static bool _useNewMethod;

    public static void Start(bool useNewMethod)
    {
        _useNewMethod = useNewMethod;
        Task.Run(HandleInputInternal);
    }

    public static bool TryDequeueCommand([MaybeNullWhen(false)] out string result) => CommandsQueue.TryDequeue(out result);

    internal static void EnqueueCommand(string command) => CommandsQueue.Enqueue(command);

    internal static void ClearQueue() => CommandsQueue.Clear();

    internal static void AddToHistory(string command)
    {
        if (!CommandsHistory.Remove(command) && CommandsHistory.Count == HistorySize)
            CommandsHistory.RemoveAt(CommandsHistory.Count - 1);

        CommandsHistory.Insert(0, command);
    }

    private static void HandleInputInternal()
    {
        ConsoleKeyInfo consoleKeyInfo;
        int historyIndex = -1;

        while (!LocalAdmin.Exited)
        {
            if (_useNewMethod)
                ReadByNewMethod();
            else
                CurrentInput = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrEmpty(CurrentInput))
                continue;

            AddToHistory(CurrentInput);

            CommandsQueue.Enqueue(CurrentInput);
            CurrentInput = "";
        }
        return;

        void ReadByNewMethod()
        {
            MethodEntry:
            ConsoleUtil.ResetCurrentLine();
            ConsoleUtil.WriteCommandsInput();

            do
            {
                while (!Console.KeyAvailable && !LocalAdmin.Exited)
                {
                    Task.Delay(50).Wait();
                }

                if (LocalAdmin.Exited)
                    return;

                consoleKeyInfo = Console.ReadKey(intercept: true);

                switch (consoleKeyInfo.Key)
                {
                    case ConsoleKey.UpArrow when CommandsHistory.Count > 0:
                        historyIndex = Math.Abs((historyIndex + 1) % CommandsHistory.Count);
                        CurrentInput = CommandsHistory[historyIndex];
                        goto MethodEntry;
                    case ConsoleKey.DownArrow when CommandsHistory.Count > 0:
                        historyIndex = Math.Abs((historyIndex - 1) % CommandsHistory.Count);
                        CurrentInput = CommandsHistory[historyIndex];
                        goto MethodEntry;
                    case ConsoleKey.Backspace when CurrentInput.Length > 0:
                        CurrentInput = CurrentInput[..^1];
                        ConsoleUtil.RemoveLastCharacter();
                        break;
                    default:
                    {
                        if (!char.IsControl(consoleKeyInfo.KeyChar) && IntroLength + CurrentInput.Length < Console.BufferWidth)
                        {
                            CurrentInput += consoleKeyInfo.KeyChar;
                            ConsoleUtil.WriteChar(consoleKeyInfo.KeyChar);
                        }
                        break;
                    }
                }
            }
            while (consoleKeyInfo.Key != ConsoleKey.Enter && !LocalAdmin.Exited);

            if (LocalAdmin.NoSetCursor)
                Console.WriteLine();
        }
    }
}