using System;
using System.Collections.Generic;
using System.IO;

namespace rpg_character;

public class Character {
    public const int EXPERIENCE_PER_LEVEL = 100;

    private string name;
    private int maxHealth;
    private string className;
    private int health;
    private int level;
    private int experience;
    private int gold;
    private int strength;
    private int defense;
    private List<string> inventory = new List<string>();

    public Character(string name, int maxHealth) : this(name, maxHealth, "Воин", 1, 0, 0, 0, 0) {
    }

    public Character(string name, int maxHealth, string className, int level, int experience,
        int gold, int strength, int defense) {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(className)) {
            throw new ArgumentException("Укажите имя и класс персонажа.");
        }

        if (maxHealth <= 0 || level <= 0) {
            throw new ArgumentException("Максимум здоровья и уровень должны быть положительными.");
        }

        checkNonNegative(experience, "experience");
        checkNonNegative(gold, "gold");
        checkNonNegative(strength, "strength");
        checkNonNegative(defense, "defense");

        this.name = name.Trim();
        this.maxHealth = maxHealth;
        this.className = className.Trim();
        health = maxHealth;
        this.level = level;
        this.experience = experience;
        this.gold = gold;
        this.strength = strength;
        this.defense = defense;
    }

    public string Name {
        get {
            return name;
        }
    }

    public int MaxHealth {
        get {
            return maxHealth;
        }
    }

    public string ClassName {
        get {
            return className;
        }
    }

    public int Strength {
        get {
            return strength;
        }
    }

    public int Defense {
        get {
            return defense;
        }
    }

    public int Health {
        get {
            return health;
        }
    }

    public int Level {
        get {
            return level;
        }
    }

    public int Experience {
        get {
            return experience;
        }
    }

    public int Gold {
        get {
            return gold;
        }
    }

    public List<string> getInventory() {
        return new List<string>(inventory);
    }

    public static Character Load(string path) {
        string[] fields = File.ReadAllText(path).Trim().Split('|', StringSplitOptions.TrimEntries);
        int maxHealth;
        int level;
        int experience;
        int gold;
        int strength;
        int defense;
        if (fields.Length != 8
            || !int.TryParse(fields[2], out maxHealth) || !int.TryParse(fields[3], out level)
            || !int.TryParse(fields[4], out experience) || !int.TryParse(fields[5], out gold)
            || !int.TryParse(fields[6], out strength) || !int.TryParse(fields[7], out defense)) {
            throw new FormatException("Ожидается имя|класс|макс. здоровье|уровень|опыт|золото|сила|защита.");
        }

        return new Character(fields[0], maxHealth, fields[1], level, experience, gold, strength, defense);
    }

    public void TakeDamage(int amount) {
        checkNonNegative(amount, "amount");
        health = Math.Max(0, health - amount);
    }

    public void Heal(int amount) {
        checkNonNegative(amount, "amount");
        health += Math.Min(amount, maxHealth - health);
    }

    public void AddExperience(int amount) {
        checkNonNegative(amount, "amount");
        experience = addAmount(experience, amount);
    }

    public void LevelUp() {
        if (experience < EXPERIENCE_PER_LEVEL) {
            throw new InvalidOperationException("Недостаточно опыта для повышения уровня.");
        }

        level = addAmount(level, 1);
        experience -= EXPERIENCE_PER_LEVEL;
    }

    public void AddGold(int amount) {
        checkNonNegative(amount, "amount");
        gold = addAmount(gold, amount);
    }

    public void SpendGold(int amount) {
        checkNonNegative(amount, "amount");
        if (gold < amount) {
            throw new InvalidOperationException("Недостаточно золота.");
        }

        gold -= amount;
    }

    public void AddItem(string item) {
        if (string.IsNullOrWhiteSpace(item)) {
            throw new InvalidOperationException("Укажите название предмета.");
        }

        inventory.Add(item.Trim());
    }

    public void RemoveItem(string item) {
        if (string.IsNullOrWhiteSpace(item) || !inventory.Remove(item.Trim())) {
            throw new InvalidOperationException("Предмета нет в инвентаре.");
        }
    }

    public override string ToString() {
        return name + " (" + className + ") | уровень " + level + " | опыт " + experience
            + " | здоровье " + health + "/" + maxHealth + " | золото " + gold + " | сила " + strength
            + " | защита " + defense;
    }

    private static void checkNonNegative(int amount, string name) {
        if (amount < 0) {
            throw new ArgumentOutOfRangeException(name, "Значение должно быть неотрицательным.");
        }
    }

    private static int addAmount(int current, int amount) {
        if (amount > int.MaxValue - current) {
            throw new OverflowException("Значение слишком большое.");
        }

        return current + amount;
    }
}
