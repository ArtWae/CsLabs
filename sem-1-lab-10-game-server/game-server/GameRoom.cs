using System.Collections.Generic;

namespace game_server;

public class GameRoom {
    private string name;
    private List<Player> players;

    public GameRoom(string name, List<Player> players) {
        this.name = name;
        this.players = players;
    }

    public string getName() {
        return name;
    }

    public List<Player> getPlayers() {
        return new List<Player>(players);
    }
}
