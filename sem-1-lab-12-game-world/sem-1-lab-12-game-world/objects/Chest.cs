namespace GameReplay;

public class Chest : GameObject {
    private bool opened;

    public Chest(int x, int y) : base(x, y) {
    }

    public override char MapSymbol {
        get {
            if (opened) {
                return 'c';
            }

            return 'C';
        }
    }

    public override string Interact(Player player) {
        if (opened) {
            return "Сундук уже открыт.";
        }

        opened = true;
        return "Сундук открыт.";
    }
}
