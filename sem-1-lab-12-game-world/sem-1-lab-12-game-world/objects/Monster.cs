namespace GameReplay;

public class Monster : GameObject {
    public Monster(int x, int y) : base(x, y) {
    }

    public override char MapSymbol {
        get {
            return 'M';
        }
    }

    public override string Interact(Player player) {
        int healthBefore = player.Health;
        player.TakeDamage(10);
        int damage = healthBefore - player.Health;
        if (damage == 10) {
            return "Монстр нанёс 10 урона.";
        }

        return "Монстр атаковал.";
    }
}
