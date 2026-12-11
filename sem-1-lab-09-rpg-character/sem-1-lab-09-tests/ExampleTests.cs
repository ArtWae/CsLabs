using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using rpg_character;

public class CharacterTests {
    [Test]
    public void TakeDamage_DoesNotMakeHealthNegative() {
        Character character = new Character("Mage", 100);
        character.TakeDamage(150);
        Assert.That(character.Health, Is.Zero);
    }

    [Test]
    public void LoadAndHeal_KeepHealthWithinLimit() {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "character.txt");
        Character character = Character.Load(path);
        character.TakeDamage(50);
        character.Heal(int.MaxValue);

        Assert.That(character.Name, Is.EqualTo("Aria"));
        Assert.That(character.Health, Is.EqualTo(100));
    }

    [Test]
    public void LevelAndGold_ChangeOnlyAfterValidOperations() {
        Character character = new Character("Mage", 100);
        character.AddGold(10);
        Assert.Throws<ArgumentException>(() => new Character(" ", 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => character.AddExperience(-1));
        Assert.Throws<InvalidOperationException>(character.LevelUp);
        Assert.Throws<InvalidOperationException>(() => character.SpendGold(11));
        Assert.That(character.Level, Is.EqualTo(1));
        Assert.That(character.Gold, Is.EqualTo(10));

        character.AddExperience(120);
        character.LevelUp();
        Assert.That(character.Level, Is.EqualTo(2));
        Assert.That(character.Experience, Is.EqualTo(20));
    }

    [Test]
    public void Inventory_RejectsInvalidOperationsAndDirectChanges() {
        Character character = new Character("Mage", 100);
        Assert.Throws<InvalidOperationException>(() => character.AddItem(" "));
        character.AddItem("Зелье");
        List<string> copy = character.getInventory();
        copy.Clear();
        Assert.That(character.getInventory(), Is.EqualTo(new string[] { "Зелье" }));
        character.RemoveItem("Зелье");
        Assert.Throws<InvalidOperationException>(() => character.RemoveItem("Зелье"));
    }
}
