using System;
using System.Collections.Generic;
using System.IO;

namespace map_editor;

public static class Program {
    private static void Main() {
        try {
            string path = Path.Combine(AppContext.BaseDirectory, "map.txt");
            run(Map.Load(path));
        } catch (Exception error) {
            Console.Error.WriteLine(error.Message);
        }
    }

    private static void run(Map map) {
        Dictionary<string, MapSnapshot> snapshots = new Dictionary<string, MapSnapshot>(StringComparer.OrdinalIgnoreCase);
        while (true) {
            Console.WriteLine("\n1 — карта | 2 — изменить клетку | 3 — переместить игрока | 4 — сохранить снимок");
            Console.WriteLine("5 — восстановить снимок | 6 — новая карта | 7 — разместить игрока | 0 — выход");
            try {
                string command = Console.ReadLine();
                if (command == null) {
                    return;
                }

                switch (command.Trim()) {
                    case "1":
                        foreach (string row in map.GetRows()) {
                            Console.WriteLine(row);
                        }
                        break;
                    case "2":
                        changeCell(map);
                        break;
                    case "3":
                        map.MovePlayer(readPosition());
                        break;
                    case "4":
                        snapshots[readText("Имя снимка: ")] = map.CreateSnapshot();
                        break;
                    case "5":
                        Console.WriteLine("Снимки: " + string.Join(", ", snapshots.Keys));
                        MapSnapshot snapshot;
                        if (!snapshots.TryGetValue(readText("Имя снимка: "), out snapshot)) {
                            throw new InvalidOperationException("Снимок не найден.");
                        }

                        map.Restore(snapshot);
                        break;
                    case "6":
                        map = new Map(readNumber("Ширина: "), readNumber("Высота: "));
                        break;
                    case "7":
                        map.PlacePlayer(readPosition());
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

    private static void changeCell(Map map) {
        Position position = readPosition();
        string symbol = readText("Тип клетки (. — земля, # — стена, W — вода, ^ — лава): ");
        if (symbol.Length != 1) {
            throw new FormatException("Укажите один символ.");
        }

        map.SetCell(position, (CellType)symbol[0]);
    }

    private static Position readPosition() {
        return new Position(readNumber("X: "), readNumber("Y: "));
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
        string input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) {
            throw new FormatException("Введите значение.");
        }

        return input.Trim();
    }
}
