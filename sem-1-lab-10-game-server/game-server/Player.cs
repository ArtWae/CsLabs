using System;

namespace game_server;

public class Player {
    private GameServer server;
    private string login;
    private int level;
    private int health;
    private bool online;

    public Player(GameServer server, string login, int level, int health, bool isOnline) {
        this.server = server;
        this.login = login;
        SetStats(level, health);
        online = isOnline;
    }

    public string getLogin() {
        return login;
    }

    public int Level {
        get {
            return level;
        }
    }

    public bool isOnline() {
        return online;
    }

    public GameRoom getRoom() {
        return server.FindRoom(this);
    }

    public void SetStats(int level, int health) {
        if (level < 1) {
            throw new ArgumentOutOfRangeException("level", "Уровень должен быть не ниже 1.");
        }

        if (health < 0) {
            throw new ArgumentOutOfRangeException("health", "Здоровье должно быть неотрицательным.");
        }

        this.level = level;
        this.health = health;
    }

    public void Connect() {
        if (online) {
            throw new InvalidOperationException("Игрок уже в сети.");
        }

        online = true;
    }

    public void Disconnect() {
        if (!online) {
            throw new InvalidOperationException("Игрок уже отключён.");
        }

        server.LeaveRoom(this);
        online = false;
    }

    public override string ToString() {
        string status = "не в сети";
        if (online) {
            status = "в сети";
        }

        GameRoom room = getRoom();
        string roomName = "—";
        if (room != null) {
            roomName = room.getName();
        }

        return login + " | уровень " + level + " | здоровье " + health + " | " + status + " | комната: " + roomName;
    }
}
