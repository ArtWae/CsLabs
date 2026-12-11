using System.Globalization;
using System.Text;
using Newtonsoft.Json;

public static class Program
{
    private const string IndexPath = "../../../index.json";
    private const string SavesDirectory = "../../../saves";
    private const string BackupsDirectory = "../../../backups";


    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        List<SaveEntry>? entries;
        try
        {
            entries = LoadIndex(IndexPath);
            if (entries == null)
            {
                return;
            }
            Directory.CreateDirectory(SavesDirectory);
            Directory.CreateDirectory(BackupsDirectory);
        }
        catch (Exception error)
        {
            ERROR($"Ошибка запуска: {error.Message}");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n1 — список | 2 — посмотреть | 3 — изменить | 4 — сделать копию");
            Console.WriteLine("5 — восстановить | 6 — удалить | 7 — выход");
            string? command = Console.ReadLine();
            switch (command)
            {
                case null:
                case "7":
                    return;
                case "1":
                    foreach (SaveEntry entry in entries)
                    {
                        LOG($"{entry.Name} ({entry.FileName}), {entry.UpdatedAt:yyyy-MM-ddTHH:mm:ss}");
                    }
                    break;
                case "2" or "3" or "4" or "5" or "6":
                    RunSaveCommand(command, entries);
                    break;
                default:
                    ERROR("Выберите пункт меню от 1 до 7.");
                    break;
            }
        }
    }

    private static void LOG(string message) => WriteColoredLine(message, ConsoleColor.Green);

    private static void ERROR(string message) => WriteColoredLine(message, ConsoleColor.Red);

    private static void WriteColoredLine(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static List<SaveEntry>? LoadIndex(string indexPath)
    {
        List<SaveEntry>? entries = ReadJson<List<SaveEntry>>(indexPath);
        if (entries == null)
        {
            return null;
        }
        foreach (SaveEntry? entry in entries)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.Name) || !IsFileName(entry.FileName))
            {
                ERROR($"Некорректная запись в файле {indexPath}.");
                return null;
            }
        }
        return entries;
    }

    public static SaveData? LoadSave(string savesDirectory, SaveEntry entry)
    {
        string? path = GetSavePath(savesDirectory, entry);
        return path == null ? null : ReadJson<SaveData>(path);
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        LOG($"Сохранение: {entry.Name}");
        LOG($"Персонаж: {save.Character}, карта: {save.Map}");
        LOG($"Координаты: ({save.Position.X}, {save.Position.Y}), здоровье: {save.Health}");
        string inventory = save.Inventory.Count == 0 ? "(пусто)" : string.Join(", ", save.Inventory);
        LOG($"Инвентарь: {inventory}");
    }

    public static SaveEntry? FindByName(List<SaveEntry> entries, string name)
    {
        return entries.Find(entry => string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    public static bool SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        string? path = GetSavePath(savesDirectory, entry);
        if (path == null)
        {
            return false;
        }
        Directory.CreateDirectory(savesDirectory);
        WriteText(path, JsonConvert.SerializeObject(save, Formatting.Indented));
        return true;
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        var settings = new JsonSerializerSettings { DateFormatString = "yyyy-MM-dd'T'HH:mm:ss" };
        WriteText(indexPath, JsonConvert.SerializeObject(entries, Formatting.Indented, settings));
    }

    public static bool CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string? savePath = GetSavePath(savesDirectory, entry);
        if (savePath == null)
        {
            return false;
        }
        Directory.CreateDirectory(backupsDirectory);
        File.Copy(savePath, Path.Combine(backupsDirectory, entry.FileName), overwrite: true);
        return true;
    }

    public static bool RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string? backupPath = GetSavePath(backupsDirectory, entry);
        if (backupPath == null)
        {
            return false;
        }
        if (!File.Exists(backupPath))
        {
            ERROR($"Резервная копия {entry.FileName} не найдена.");
            return false;
        }
        Directory.CreateDirectory(savesDirectory);
        File.Copy(backupPath, Path.Combine(savesDirectory, entry.FileName), overwrite: true);
        return true;
    }

    public static bool DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string? path = GetSavePath(savesDirectory, entry);
        if (path == null)
        {
            return false;
        }
        string? pendingDelete = null;
        if (File.Exists(path))
        {
            pendingDelete = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.Move(path, pendingDelete);
        }
        else
        {
            ERROR($"Файл {path} уже отсутствует.");
        }

        var remaining = new List<SaveEntry>(entries);
        remaining.Remove(entry);
        try
        {
            SaveIndex(indexPath, remaining);
        }
        catch (Exception error)
        {
            ERROR($"Не удалось обновить индекс {indexPath}: {error.Message}");
            if (pendingDelete != null)
            {
                File.Move(pendingDelete, path);
            }
            return false;
        }

        entries.Remove(entry);
        if (pendingDelete != null)
        {
            File.Delete(pendingDelete);
        }
        return true;
    }


    private static void RunSaveCommand(string command, List<SaveEntry> entries)
    {
        Console.Write("Имя сохранения: ");
        string? name = Console.ReadLine();
        if (name == null)
        {
            return;
        }
        SaveEntry? entry = FindByName(entries, name.Trim());
        if (entry == null)
        {
            ERROR("Сохранение с таким именем не найдено.");
            return;
        }

        try
        {
            string action;
            bool success;
            switch (command)
            {
                case "2":
                    SaveData? save = LoadSave(SavesDirectory, entry);
                    if (save == null)
                    {
                        return;
                    }
                    PrintSave(entry, save);
                    action = "Просмотр";
                    success = true;
                    break;
                case "3":
                    success = EditSave(entries, entry);
                    action = "Изменение";
                    break;
                case "4":
                    success = CreateBackup(SavesDirectory, BackupsDirectory, entry);
                    action = "Резервное копирование";
                    break;
                case "5":
                    success = RestoreBackup(SavesDirectory, BackupsDirectory, entry);
                    action = "Восстановление";
                    break;
                default:
                    success = DeleteSave(SavesDirectory, IndexPath, entries, entry);
                    action = "Удаление";
                    break;
            }
            if (success)
            {
                LOG($"{action}: {entry.Name}.");
                File.AppendAllText("operations.log", $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {entry.Name} | {action}{Environment.NewLine}", Encoding.UTF8);
            }
        }
        catch (Exception error)
        {
            ERROR($"Ошибка для {entry.Name}: {error.Message}");
        }
    }
    
    private static bool EditSave(List<SaveEntry> entries, SaveEntry entry)
    {
        string? path = GetSavePath(SavesDirectory, entry);
        if (path == null)
        {
            return false;
        }
        string oldJson = File.ReadAllText(path, Encoding.UTF8);
        SaveData? save = ParseJson<SaveData>(oldJson, path);
        if (save == null)
        {
            return false;
        }
        Console.WriteLine("Пустая строка сохраняет прежнее значение.");
        string? map = ReadEditValue("Новая карта: ");
        if (map == null
            || !TryReadOptionalNumber("Новый X: ", save.Position.X, out int x)
            || !TryReadOptionalNumber("Новый Y: ", save.Position.Y, out int y)
            || !TryReadOptionalNumber("Новое здоровье: ", save.Health, out int health))
        {
            return false;
        }
        if (health < 0)
        {
            ERROR("Здоровье должно быть неотрицательным.");
            return false;
        }
        string? inventory = ReadEditValue("Предметы через запятую (или - для очистки): ");
        if (inventory == null)
        {
            return false;
        }

        if (map.Length > 0)
        {
            save.Map = map;
        }
        save.Position = new Position { X = x, Y = y };
        save.Health = health;
        if (inventory == "-")
        {
            save.Inventory.Clear();
        }
        else if (inventory.Length > 0)
        {
            save.Inventory = new List<string>(inventory.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries));
        }

        DateTime previousUpdate = entry.UpdatedAt;
        if (!SaveGame(SavesDirectory, entry, save))
        {
            return false;
        }
        entry.UpdatedAt = DateTime.Now;
        try
        {
            SaveIndex(IndexPath, entries);
        }
        catch (Exception error)
        {
            ERROR($"Не удалось обновить индекс {IndexPath}: {error.Message}");
            entry.UpdatedAt = previousUpdate;
            WriteText(path, oldJson);
            return false;
        }
        return true;
    }

    private static string? ReadEditValue(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();
        if (input == null)
        {
            ERROR("Ввод завершён.");
        }
        return input;
    }

    private static bool TryReadOptionalNumber(string prompt, int current, out int value)
    {
        value = current;
        string? input = ReadEditValue(prompt);
        if (input == null)
        {
            return false;
        }
        if (input.Length == 0)
        {
            return true;
        }
        if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
        {
            ERROR("Нужно ввести целое число.");
            return false;
        }
        return true;
    }

    private static T? ReadJson<T>(string path) where T : class
    {
        return ParseJson<T>(File.ReadAllText(path, Encoding.UTF8), path);
    }

    private static T? ParseJson<T>(string json, string path) where T : class
    {
        try
        {
            T? data = JsonConvert.DeserializeObject<T>(json);
            if (data == null)
            {
                ERROR($"В файле {path} нет данных.");
            }
            return data;
        }
        catch (JsonException error)
        {
            ERROR($"Некорректный JSON в файле {path}. {error.Message}");
            return null;
        }
    }
    
    private static bool IsFileName(string? name)
    {
        return name != null && name.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            && !name.Contains('/') && !name.Contains('\\') && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
    }

    private static string? GetSavePath(string directory, SaveEntry entry)
    {
        if (!IsFileName(entry.FileName))
        {
            ERROR($"Некорректное имя файла сохранения: {entry.FileName}.");
            return null;
        }
        return Path.Combine(directory, entry.FileName);
    }
    
    private static void WriteText(string path, string text)
    {
        string tempPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(tempPath, text, new UTF8Encoding(false));
            File.Move(tempPath, path, overwrite: true);
        }
        finally
        {
            File.Delete(tempPath);
        }
    }
}
