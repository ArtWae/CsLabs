using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace game_server;

public static class Program {
    private static void Main(string[] args) {
        try {
            string path = Path.Combine(AppContext.BaseDirectory, "players.csv");
            if (args.Length > 0) {
                path = args[0];
            }

            run(GameServer.Load(path));
        } catch (Exception error) {
            Console.Error.WriteLine(error.Message);
        }
    }

    private static void run(GameServer server) {
        while (true) {
            Console.WriteLine("\n1 — подключить | 2 — отключить | 3 — список игроков | 4 — поиск");
            Console.WriteLine("5 — изменить характеристики | 6 — игрок | 7 — проверка скорости поиска");
            Console.WriteLine("8 — создать комнату | 9 — переместить в комнату | 10 — список комнат | 0 — выход");
            try {
                string command = Console.ReadLine();
                if (command == null) {
                    return;
                }

                switch (command.Trim()) {
                    case "1":
                        Console.WriteLine(server.Connect(readLogin()));
                        break;
                    case "2":
                        server.Disconnect(readLogin());
                        break;
                    case "3":
                        foreach (Player player in server.getPlayers()) {
                            Console.WriteLine(player);
                        }
                        break;
                    case "4":
                        Console.WriteLine(server.GetPlayer(readLogin()).getLogin());
                        break;
                    case "5":
                        changeStats(server);
                        break;
                    case "6":
                        Console.WriteLine(server.GetPlayer(readLogin()));
                        break;
                    case "7":
                        compareSearch(server);
                        break;
                    case "8":
                        server.CreateRoom(readText("Название комнаты: "));
                        break;
                    case "9":
                        server.MovePlayer(readLogin(), readText("Название комнаты: "));
                        break;
                    case "10":
                        printRooms(server);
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

    private static void changeStats(GameServer server) {
        Player player = server.GetPlayer(readLogin());
        player.SetStats(readNumber("Уровень: "), readNumber("Здоровье: "));
    }

    private static void printRooms(GameServer server) {
        foreach (GameRoom room in server.getRooms()) {
            List<string> logins = new List<string>();
            foreach (Player player in room.getPlayers()) {
                logins.Add(player.getLogin());
            }

            Console.WriteLine(room.getName() + ": " + string.Join(", ", logins));
        }
    }

    private static void compareSearch(GameServer server) {
        List<Player> players = server.getPlayers();
        int playerCount = players.Count;
        if (playerCount == 0) {
            throw new InvalidOperationException("Список игроков пуст.");
        }

        string login = players[playerCount - 1].getLogin();
        const int REPEATS = 10000;
        TimeSpan listTime = measureSearch(server, login, REPEATS, false);
        TimeSpan dictionaryTime = measureSearch(server, login, REPEATS, true);

        Console.WriteLine("Игроков: " + playerCount + ". Поиск " + login + ", повторов: " + REPEATS + ".");
        Console.WriteLine("Список: " + listTime.TotalMilliseconds.ToString("F3") + " мс");
        Console.WriteLine("Словарь: " + dictionaryTime.TotalMilliseconds.ToString("F3") + " мс");
    }

    private static TimeSpan measureSearch(GameServer server, string login, int repeats, bool useDictionary) {
        for (int i = 0; i < 100; i++) {
            findPlayer(server, login, useDictionary);
        }

        Stopwatch timer = Stopwatch.StartNew();
        Player found = null;
        for (int i = 0; i < repeats; i++) {
            found = findPlayer(server, login, useDictionary);
        }

        timer.Stop();
        if (found == null) {
            throw new InvalidOperationException("Игрок не найден.");
        }

        return timer.Elapsed;
    }

    private static Player findPlayer(GameServer server, string login, bool useDictionary) {
        if (useDictionary) {
            return server.FindByLogin(login);
        }

        return server.FindByLoginInList(login);
    }

    private static string readLogin() {
        return readText("Логин: ");
    }

    private static string readText(string prompt) {
        Console.Write(prompt);
        string text = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(text)) {
            throw new FormatException("Введите значение.");
        }

        return text.Trim();
    }

    private static int readNumber(string prompt) {
        int number;
        if (!int.TryParse(readText(prompt), out number)) {
            throw new FormatException("Введите целое число.");
        }

        return number;
    }
}
