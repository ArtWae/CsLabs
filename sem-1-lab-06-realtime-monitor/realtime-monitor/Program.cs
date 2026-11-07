namespace realtime_monitor;

class Program {
    private static Monitor history = new Monitor();
    private static object sync = new object();
    private static int[] scales = { 1, 10, 60, 300 };
    private static int secondsPerColumn = 1;
    private static bool monitoring;

    static void Main(string[] args) {
        if (args.Length == 0) {
            RunLive();
        } else if (args.Length == 1) {
            RunFromFile(args[0]);
        } else {
            Error("Укажите один путь к файлу или запустите программу без аргументов.");
        }
    }

    private static void RunLive() {
        ServerMonitor server = new ServerMonitor();
        server.DataReceived += OnDataReceived;
        monitoring = true;
        DrawDashboard();
        server.Start();

        try {
            while (true) {
                string? command = Console.ReadLine();

                if (string.IsNullOrEmpty(command)) {
                    break;
                }

                if (int.TryParse(command, out int choice) && choice >= 0 && choice < scales.Length) {
                    lock (sync) {
                        secondsPerColumn = scales[choice];
                        DrawDashboard();
                    }
                }
            }
        } finally {
            lock (sync) {
                monitoring = false;
                server.Stop();
            }
        }

        Log("Мониторинг завершён.");
    }

    private static void OnDataReceived(double cpu, double memory, double temperature) {
        lock (sync) {
            if (monitoring) {
                history.AddMeasurement(cpu, memory, temperature);
                DrawDashboard();
            }
        }
    }

    private static void RunFromFile(string path) {
        try {
            int lineNumber = 0;
            foreach (string line in File.ReadLines(path)) {
                lineNumber++;
                if (string.IsNullOrWhiteSpace(line)) {
                    continue;
                }

                string[] values = line.Split('|');
                if (values.Length != 3
                    || !int.TryParse(values[0], out int cpu) || cpu < 0 || cpu > 100
                    || !int.TryParse(values[1], out int memory) || memory < 0 || memory > 100
                    || !int.TryParse(values[2], out int temperature)) {
                    Error($"Строка {lineNumber}. Ожидаются загрузка и память в процентах от 0 до 100 и температура в °C, через |.");
                    return;
                }

                history.AddMeasurement(cpu, memory, temperature);
            }
        } catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException) {
            Error($"Не удалось прочитать файл «{path}». {exception.Message}");
            return;
        }

        if (!history.HasMeasurements()) {
            Error("В файле нет измерений.");
            return;
        }

        DrawDashboard();
    }

    private static void DrawDashboard() {
        Console.Clear();

        Log($"Мониторинг сервера | Режим: {secondsPerColumn} с/столбец");
        if (history.HasMeasurements()) {
            Log("           Сейчас | Текущий уровень      | История");
            DrawMetric(0, "ЦП", "%");
            DrawMetric(1, "Память", "%");
            DrawMetric(2, "Темп. ЦП", "°C");
        } else {
            Log("Ожидание первого измерения...");
        }

        if (monitoring) {
            Log("0 — 1 с, 1 — 10 с, 2 — 1 мин, 3 — 5 мин.");
            Log("Режим — цифра и Enter. Выход — пустая строка.");
        }
    }

    private static void DrawMetric(int metric, string name, string unit) {
        int current = history.GetCurrent(metric);
        int filled = (Math.Clamp(current, 0, 100) + 2) / 5;
        string bar = new string('#', filled) + new string('.', Monitor.GRAPHWIDTH - filled);
        string graph = Monitor.RenderGraph(history.GetColumns(metric, secondsPerColumn));
        string value = $"{current} {unit}";
        Log($"{name,-9} {value,7} |{bar}| |{graph}|");
    }

    private static void Log(string message) {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    private static void Error(string message) {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine(message);
        Console.ResetColor();
        Environment.ExitCode = 1;
    }
}
