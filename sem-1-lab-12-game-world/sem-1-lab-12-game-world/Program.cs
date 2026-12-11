using System;
using System.IO;
using System.Text;

namespace GameReplay;

public static class Program {
    private static void Main(string[] args) {
        if (args.Length != 0 && args.Length != 2) {
            Console.Error.WriteLine("Укажите пути к карте и сценарию или запустите программу без аргументов.");
            return;
        }

        string worldPath;
        string interactionsPath;
        if (args.Length == 2) {
            worldPath = args[0];
            interactionsPath = args[1];
        } else {
            worldPath = Path.Combine(AppContext.BaseDirectory, "world.txt");
            interactionsPath = Path.Combine(AppContext.BaseDirectory, "interactions.txt");
        }

        try {
            IReplaySession session = GameSession.Load(worldPath, interactionsPath);
            ReplayScreen.Run(session);
        } catch (Exception error) {
            Console.Error.WriteLine(error.Message);
        }
    }

    public static void AppendGameEvent(this StringBuilder log, int step, ReplayCell target, string message, bool healthChanged, int health) {
        log.Append("Ход ").Append(step).Append(" | (").Append(target.X).Append(", ").Append(target.Y)
            .Append(") | ").Append(message);
        if (healthChanged) {
            log.Append(" Здоровье: ").Append(health).Append('.');
        }

        log.AppendLine();
    }
}
