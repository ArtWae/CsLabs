namespace GameReplay;

public class Trap : GameObject {
    private bool triggered;

    public Trap(int x, int y) : base(x, y) {
    }

    public override char MapSymbol {
        get {
            if (triggered) {
                return 't';
            }

            return 'T';
        }
    }

    public override string Interact(Player player) {
        if (triggered) {
            return "Ловушка уже сработала.";
        }

        triggered = true;
        player.TakeDamage(15);
        return "Ловушка сработала.";
    }
}
