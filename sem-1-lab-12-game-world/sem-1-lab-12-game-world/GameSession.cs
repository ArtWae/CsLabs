using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GameReplay;

public class GameSession : IReplaySession {
    private World world;
    private List<ReplayCell> targets;
    private StringBuilder log = new StringBuilder();
    private string logPath;
    private int completedSteps;
    private ReplayCell lastTarget;

    private GameSession(World world, List<ReplayCell> targets, string logPath) {
        this.world = world;
        this.targets = targets;
        this.logPath = logPath;
    }

    public static GameSession Load(string worldPath, string interactionsPath) {
        return Load(worldPath, interactionsPath, "game.log");
    }

    public static GameSession Load(string worldPath, string interactionsPath, string logPath) {
        World world = World.Load(worldPath);
        List<ReplayCell> targets = new List<ReplayCell>();
        foreach (string line in File.ReadLines(interactionsPath)) {
            string[] parts = line.Split('|');
            int x;
            int y;
            if (parts.Length != 2 || !int.TryParse(parts[0], out x) || !int.TryParse(parts[1], out y)) {
                throw new FormatException("Строка " + (targets.Count + 1) + ": ожидается x|y.");
            }

            targets.Add(new ReplayCell(x, y));
        }

        if (targets.Count == 0) {
            throw new FormatException("В сценарии нет ходов.");
        }

        return new GameSession(world, targets, logPath);
    }

    public ReplayFrame GetFrame() {
        string[] rows = world.GetRows();
        int health = world.Player.Health;
        string logText = log.ToString();
        if (completedSteps == 0) {
            return new ReplayFrame(rows, health, completedSteps, targets.Count, null, logText);
        }

        return new ReplayFrame(rows, health, completedSteps, targets.Count, lastTarget, logText);
    }

    public void Step() {
        if (completedSteps == targets.Count) {
            return;
        }

        ReplayCell target = targets[completedSteps];
        GameObject gameObject = world.FindAt(target.X, target.Y);
        int healthBefore = world.Player.Health;
        string message = "Объект для взаимодействия отсутствует.";
        if (gameObject != null) {
            message = gameObject.Interact(world.Player);
        }

        lastTarget = target;
        completedSteps++;
        int health = world.Player.Health;
        log.AppendGameEvent(completedSteps, target, message, health != healthBefore, health);
        if (completedSteps == targets.Count) {
            log.AppendLine("Итоговое здоровье: " + health + ".");
            File.WriteAllText(logPath, log.ToString());
        }
    }
}
