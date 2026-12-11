using System;

namespace GameReplay;

public class Player {
    public const int MAX_HEALTH = 30;

    private int health = MAX_HEALTH;

    public int Health {
        get {
            return health;
        }
    }

    public void TakeDamage(int amount) {
        checkAmount(amount);
        health = Math.Max(0, health - amount);
    }

    public void Heal(int amount) {
        checkAmount(amount);
        health += Math.Min(amount, MAX_HEALTH - health);
    }

    private static void checkAmount(int amount) {
        if (amount < 0) {
            throw new ArgumentOutOfRangeException("amount", "Значение должно быть неотрицательным.");
        }
    }
}
