using System;
using System.Collections.Generic;
using System.IO;

namespace game_server;

public class GameServer {
    private List<Player> players = new List<Player>();
    private Dictionary<string, Player> playersByLogin = new Dictionary<string, Player>(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, RoomData> rooms = new Dictionary<string, RoomData>(StringComparer.OrdinalIgnoreCase);

    public List<Player> getPlayers() {
        return new List<Player>(players);
    }

    public List<GameRoom> getRooms() {
        List<GameRoom> result = new List<GameRoom>();
        foreach (RoomData data in rooms.Values) {
            result.Add(data.Room);
        }

        return result;
    }

    public static GameServer Load(string path) {
        GameServer server = new GameServer();
        int lineNumber = 0;
        foreach (string line in File.ReadLines(path)) {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line)) {
                continue;
            }

            string[] fields = line.Split('|', StringSplitOptions.TrimEntries);
            int level;
            int health;
            bool isOnline;
            if (fields.Length != 4 || string.IsNullOrEmpty(fields[0])
                || !int.TryParse(fields[1], out level) || level < 1
                || !int.TryParse(fields[2], out health) || health < 0
                || !bool.TryParse(fields[3], out isOnline)) {
                throw new FormatException("Строка " + lineNumber + ": ожидается login|level|health|isOnline.");
            }

            if (server.FindByLogin(fields[0]) != null) {
                throw new FormatException("Строка " + lineNumber + ": повторяется логин " + fields[0] + ".");
            }

            server.addPlayer(new Player(server, fields[0], level, health, isOnline));
        }

        return server;
    }

    public Player FindByLogin(string login) {
        Player player;
        playersByLogin.TryGetValue(login, out player);
        return player;
    }

    public Player FindByLoginInList(string login) {
        foreach (Player player in players) {
            if (string.Equals(player.getLogin(), login, StringComparison.OrdinalIgnoreCase)) {
                return player;
            }
        }

        return null;
    }

    public Player Connect(string login) {
        if (string.IsNullOrWhiteSpace(login)) {
            throw new ArgumentException("Укажите логин.");
        }

        login = login.Trim();
        Player player = FindByLogin(login);
        if (player == null) {
            player = new Player(this, login, 1, 100, true);
            addPlayer(player);
        } else {
            player.Connect();
        }

        return player;
    }

    public void Disconnect(string login) {
        GetPlayer(login).Disconnect();
    }

    public Player GetPlayer(string login) {
        Player player = FindByLogin(login);
        if (player == null) {
            throw new InvalidOperationException("Игрок «" + login + "» не найден.");
        }

        return player;
    }

    public void CreateRoom(string name) {
        if (string.IsNullOrWhiteSpace(name)) {
            throw new ArgumentException("Укажите название комнаты.");
        }

        name = name.Trim();
        if (rooms.ContainsKey(name)) {
            throw new InvalidOperationException("Такая комната уже есть.");
        }

        rooms.Add(name, new RoomData(name));
    }

    public void MovePlayer(string login, string roomName) {
        Player player = GetPlayer(login);
        if (!player.isOnline()) {
            throw new InvalidOperationException("Игрок должен быть в сети.");
        }

        RoomData target;
        if (!rooms.TryGetValue(roomName, out target)) {
            throw new InvalidOperationException("Комната не найдена.");
        }

        RoomData current = findRoomData(player);
        if (current == target) {
            return;
        }

        target.Players.Add(player);
        if (current != null) {
            current.Players.Remove(player);
        }
    }

    public GameRoom FindRoom(Player player) {
        RoomData room = findRoomData(player);
        if (room == null) {
            return null;
        }

        return room.Room;
    }

    public void LeaveRoom(Player player) {
        RoomData room = findRoomData(player);
        if (room != null) {
            room.Players.Remove(player);
        }
    }

    private RoomData findRoomData(Player player) {
        foreach (RoomData room in rooms.Values) {
            if (room.Players.Contains(player)) {
                return room;
            }
        }

        return null;
    }

    private void addPlayer(Player player) {
        playersByLogin.Add(player.getLogin(), player);
        players.Add(player);
    }

    private class RoomData {
        public List<Player> Players = new List<Player>();
        public GameRoom Room;

        public RoomData(string name) {
            Room = new GameRoom(name, Players);
        }
    }
}
