using System;
using System.Collections.Generic;
using System.IO;

namespace inventory_stacks;

public static class Program {
    private static void Main() {
        try {
            string path = Path.Combine(AppContext.BaseDirectory, "stacks.txt");
            run(loadStacks(path));
        } catch (Exception error) {
            Console.Error.WriteLine(error.Message);
        }
    }

    private static List<ItemStack> loadStacks(string path) {
        List<ItemStack> stacks = new List<ItemStack>();
        int lineNumber = 0;
        foreach (string line in File.ReadLines(path)) {
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line)) {
                continue;
            }

            string[] fields = line.Split('|', StringSplitOptions.TrimEntries);
            int count;
            if (fields.Length != 2 || !int.TryParse(fields[1], out count)) {
                throw new FormatException("Строка " + lineNumber + ": ожидается предмет|количество.");
            }

            stacks.Add(new ItemStack(fields[0], count));
        }

        return stacks;
    }

    private static void run(List<ItemStack> stacks) {
        printStacks(stacks);
        while (true) {
            Console.WriteLine("\n1 — создать | 2 — объединить | 3 — разделить | 4 — сравнить");
            Console.WriteLine("5 — показать стопки | 6 — убрать предметы из стопки | 0 — выход");
            try {
                string command = Console.ReadLine();
                if (command == null) {
                    return;
                }

                switch (command.Trim()) {
                    case "1":
                        stacks.Add(new ItemStack(readText("Предмет: "), readNumber("Количество: ")));
                        break;
                    case "2":
                        mergeStacks(stacks);
                        break;
                    case "3":
                        splitStack(stacks);
                        break;
                    case "4":
                        compareStacks(stacks);
                        break;
                    case "5":
                        printStacks(stacks);
                        break;
                    case "6":
                        int index = readIndex(stacks, "Номер стопки: ");
                        stacks[index] -= readNumber("Сколько убрать: ");
                        break;
                    case "0":
                        return;
                    default:
                        Console.Error.WriteLine("Неизвестная команда.");
                        break;
                }
            } catch (Exception error) {
                if (!(error is ArgumentException || error is FormatException || error is InvalidOperationException)) {
                    throw;
                }

                Console.Error.WriteLine(error.Message);
            }
        }
    }

    private static void mergeStacks(List<ItemStack> stacks) {
        int first = readIndex(stacks, "Первая стопка: ");
        int second = readIndex(stacks, "Вторая стопка: ");
        if (first == second) {
            throw new InvalidOperationException("Выберите две разные стопки.");
        }

        List<ItemStack> result = stacks[first].SplitWithOverflow(stacks[second]);
        int insertAt = Math.Min(first, second);
        stacks.RemoveAt(Math.Max(first, second));
        stacks.RemoveAt(insertAt);
        stacks.InsertRange(insertAt, result);
    }

    private static void splitStack(List<ItemStack> stacks) {
        int index = readIndex(stacks, "Номер стопки: ");
        List<ItemStack> result = stacks[index].Split(readNumber("На сколько частей: "));
        stacks.RemoveAt(index);
        stacks.InsertRange(index, result);
    }

    private static void compareStacks(List<ItemStack> stacks) {
        int first = readIndex(stacks, "Первая стопка: ");
        int second = readIndex(stacks, "Вторая стопка: ");
        if (stacks[first] == stacks[second]) {
            Console.WriteLine("Стопки одинаковые.");
        } else {
            Console.WriteLine("Стопки различаются.");
        }
    }

    private static void printStacks(List<ItemStack> stacks) {
        for (int i = 0; i < stacks.Count; i++) {
            Console.WriteLine((i + 1) + ". " + stacks[i]);
        }
    }

    private static int readIndex(List<ItemStack> stacks, string prompt) {
        int number = readNumber(prompt);
        if (number < 1 || number > stacks.Count) {
            throw new InvalidOperationException("Такой стопки нет.");
        }

        return number - 1;
    }

    private static int readNumber(string prompt) {
        int number;
        if (!int.TryParse(readText(prompt), out number)) {
            throw new FormatException("Введите целое число.");
        }

        return number;
    }

    private static string readText(string prompt) {
        Console.Write(prompt);
        string text = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(text)) {
            throw new FormatException("Введите значение.");
        }

        return text.Trim();
    }
}
