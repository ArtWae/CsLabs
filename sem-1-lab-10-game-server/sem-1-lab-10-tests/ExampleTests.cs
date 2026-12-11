using System;
using System.IO;
using NUnit.Framework;
using game_server;

public class GameServerTests {
    [Test]
    public void FindByLogin_ReturnsExpectedPlayer() {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "players.csv");
        GameServer server = GameServer.Load(path);

        Player player = server.FindByLogin("PixelMage");
        Assert.That(server.GetPlayer("PixelMage").Level, Is.EqualTo(12));
        Assert.That(server.FindByLoginInList("pixelmage"), Is.SameAs(player));
    }

    [Test]
    public void Connect_AgainUsesSamePlayerAndKeepsListOrder() {
        GameServer server = new GameServer();
        Player first = server.Connect("First");
        Player second = server.Connect("Second");
        first.SetStats(3, 80);
        Assert.Throws<InvalidOperationException>(() => server.Connect("first"));

        server.Disconnect("First");
        Assert.That(server.Connect("FIRST"), Is.SameAs(first));
        server.getPlayers().Clear();
        Assert.That(server.getPlayers(), Is.EqualTo(new Player[] { first, second }));
        Assert.That(first.Level, Is.EqualTo(3));
    }

    [Test]
    public void MovePlayer_ChangesRoomsAndDisconnectRemovesPlayer() {
        GameServer server = new GameServer();
        Player player = server.Connect("First");
        server.CreateRoom("Лобби");
        server.CreateRoom("Арена");

        server.MovePlayer("First", "Лобби");
        GameRoom lobby = player.getRoom();
        if (lobby == null) {
            Assert.Fail("Игрок не попал в лобби.");
            return;
        }
        server.MovePlayer("First", "Арена");
        GameRoom arena = player.getRoom();
        if (arena == null) {
            Assert.Fail("Игрок не попал на арену.");
            return;
        }
        server.MovePlayer("First", "Арена");
        Assert.That(lobby.getPlayers(), Is.Empty);
        arena.getPlayers().Clear();
        Assert.That(arena.getPlayers(), Is.EqualTo(new Player[] { player }));

        server.Disconnect("First");
        Assert.That(arena.getPlayers(), Is.Empty);
        Assert.That(player.getRoom(), Is.Null);
    }
}
