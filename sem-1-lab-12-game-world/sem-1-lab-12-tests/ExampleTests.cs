using System;
using System.IO;
using GameReplay;
using NUnit.Framework;

public class WorldTests {
    [Test]
    public void Interact_ChangesPlayerHealthDependingOnObject() {
        World world = World.Load(getPath("world.txt"));
        GameObject monster = findObject(world, 5, 1);
        GameObject campfire = findObject(world, 5, 4);

        monster.Interact(world.Player);
        Assert.That(world.Player.Health, Is.EqualTo(20));

        campfire.Interact(world.Player);
        Assert.That(world.Player.Health, Is.EqualTo(25));
    }

    [Test]
    public void Interact_TwiceWithSameChest_ReportsDifferentResults() {
        World world = World.Load(getPath("world.txt"));
        GameObject chest = findObject(world, 7, 3);

        string firstResult = chest.Interact(world.Player);
        string secondResult = chest.Interact(world.Player);

        Assert.That(secondResult, Is.Not.EqualTo(firstResult));
        Assert.That(world.GetRows()[3][7], Is.EqualTo('c'));
        Assert.That(world.GetRows()[5][9], Is.EqualTo('C'));
    }

    [Test]
    public void Replay_SavesLogOnceAfterAllStepsAndKeepsMissingTarget() {
        string logPath = Path.Combine(Path.GetTempPath(), "game-" + Guid.NewGuid().ToString("N") + ".log");
        try {
            GameSession session = GameSession.Load(getPath("world.txt"), getPath("interactions.txt"), logPath);
            ReplayFrame initial = session.GetFrame();
            Assert.That(initial.CompletedSteps, Is.Zero);
            Assert.That(initial.TotalSteps, Is.EqualTo(18));
            Assert.That(initial.Health, Is.EqualTo(30));
            Assert.That(initial.LastTarget, Is.Null);
            Assert.That(initial.LogText, Is.Empty);

            for (int i = 0; i < 16; i++) {
                session.Step();
            }

            ReplayFrame outside = session.GetFrame();
            Assert.That(outside.LastTarget, Is.EqualTo(new ReplayCell(12, 2)));
            Assert.That(outside.LogText, Does.Contain("Ход 16 | (12, 2) | Объект для взаимодействия отсутствует."));
            Assert.That(File.Exists(logPath), Is.False);

            session.Step();
            session.Step();
            ReplayFrame final = session.GetFrame();
            Assert.That(final.Health, Is.EqualTo(10));
            Assert.That(final.CompletedSteps, Is.EqualTo(18));
            Assert.That(final.LogText, Does.Contain("Итоговое здоровье: 10."));
            Assert.That(File.ReadAllText(logPath), Is.EqualTo(final.LogText));

            session.Step();
            Assert.That(session.GetFrame().LogText, Is.EqualTo(final.LogText));
        } finally {
            File.Delete(logPath);
        }
    }

    [Test]
    public void Trap_OnlyDamagesPlayerOnFirstInteraction() {
        World world = World.Load(getPath("world-trap.txt"));
        GameObject trap = findObject(world, 4, 3);

        string first = trap.Interact(world.Player);
        Assert.That(world.Player.Health, Is.EqualTo(15));

        string second = trap.Interact(world.Player);
        Assert.That(second, Is.Not.EqualTo(first));
        Assert.That(world.Player.Health, Is.EqualTo(15));
        Assert.That(world.GetRows()[3][4], Is.EqualTo('t'));
    }

    private static string getPath(string file) {
        return Path.Combine(TestContext.CurrentContext.TestDirectory, file);
    }

    private static GameObject findObject(World world, int x, int y) {
        GameObject target = world.FindAt(x, y);
        if (target == null) {
            throw new InvalidOperationException("На карте отсутствует объект теста.");
        }

        return target;
    }
}
