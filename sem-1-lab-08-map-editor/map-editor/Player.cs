namespace map_editor;

public struct Player {
    private Position position;

    public Player(Position position) {
        this.position = position;
    }

    public Position Position {
        get {
            return position;
        }
    }
}
