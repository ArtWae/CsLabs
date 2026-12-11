namespace GameReplay;

public abstract class GameObject {
    private int x;
    private int y;

    protected GameObject(int x, int y) {
        this.x = x;
        this.y = y;
    }

    public int getX() {
        return x;
    }

    public int getY() {
        return y;
    }

    public abstract char MapSymbol { get; }

    public abstract string Interact(Player player);
}
