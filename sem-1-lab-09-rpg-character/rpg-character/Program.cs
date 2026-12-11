using System;
using System.Collections.Generic;
using System.IO;

namespace rpg_character;

public static class Program {
    private static void Main() {
        try {
            string path = Path.Combine(AppContext.BaseDirectory, "character.txt");
            run(Character.Load(path));
        } catch (Exception error) {
            Console.Error.WriteLine(error.Message);
        }
    }

    private static void run(Character character) {
        while (true) {
            Console.WriteLine("\n1 — персонаж | 2 — урон | 3 — лечение | 4 — начислить опыт");
            Console.WriteLine("5 — получить золото | 6 — потратить золото | 7 — повысить уровень");
            Console.WriteLine("8 — добавить предмет | 9 — удалить предмет | 0 — выход");
            try {
                string command = Console.ReadLine();
                if (command == null) {
                    return;
                }

                switch (command.Trim()) {
                    case "1":
                        Console.WriteLine(character);
                        List<string> items = character.getInventory();
                        if (items.Count == 0) {
                            Console.WriteLine("Инвентарь: пусто");
                        } else {
                            Console.WriteLine("Инвентарь: " + string.Join(", ", items));
                        }
                        break;
                    case "2":
                        character.TakeDamage(readAmount());
                        break;
                    case "3":
                        character.Heal(readAmount());
                        break;
                    case "4":
                        character.AddExperience(readAmount());
                        break;
                    case "5":
                        character.AddGold(readAmount());
                        break;
                    case "6":
                        character.SpendGold(readAmount());
                        break;
                    case "7":
                        character.LevelUp();
                        break;
                    case "8":
                        character.AddItem(readItem());
                        break;
                    case "9":
                        character.RemoveItem(readItem());
                        break;
                    case "0":
                        return;
                    default:
                        Console.Error.WriteLine("Неизвестная команда.");
                        break;
                }
            } catch (Exception error) {
                if (!(error is ArgumentException || error is FormatException || error is InvalidOperationException || error is OverflowException)) {
                    throw;
                }

                Console.Error.WriteLine(error.Message);
            }
        }
    }

    private static int readAmount() {
        Console.Write("Количество: ");
        int amount;
        if (!int.TryParse(Console.ReadLine(), out amount)) {
            throw new FormatException("Введите целое число.");
        }

        return amount;
    }

    private static string readItem() {
        Console.Write("Предмет: ");
        string item = Console.ReadLine();
        if (item == null) {
            return "";
        }

        return item;
    }
}
