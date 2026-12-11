namespace GameReplay;

public class Campfire : GameObject {
    public Campfire(int x, int y) : base(x, y) {
    }

    public override char MapSymbol {
        get {
            return 'F';
        }
    }

    public override string Interact(Player player) {
        int healthBefore = player.Health;
        player.Heal(5);
        int restored = player.Health - healthBefore;
        if (restored == 0) {
            return "У игрока уже полное здоровье.";
        }

        return "Костёр восстановил " + restored + " здоровья.";
    }
}
