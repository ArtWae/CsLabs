using System;
using System.IO;

namespace GameReplay;

public class World {
    private string[] rows;
    private GameObject[,] objects;
    private Player player = new Player();

    private World(string[] rows, int width) {
        this.rows = rows;
        objects = new GameObject[rows.Length, width];
        for (int y = 0; y < rows.Length; y++) {
            for (int x = 0; x < width; x++) {
                objects[y, x] = createObject(rows[y][x], x, y);
            }
        }
    }

    public Player Player {
        get {
            return player;
        }
    }

    public static World Load(string path) {
        string[] lines = File.ReadAllLines(path);
        if (lines.Length == 0) {
            throw new FormatException("В файле нет карты мира.");
        }

        string[] size = lines[0].Split('|');
        int width;
        int height;
        if (size.Length != 2 || !int.TryParse(size[0], out width) || !int.TryParse(size[1], out height)
            || width <= 0 || height <= 0 || lines.Length - 1 != height) {
            throw new FormatException("Некорректный размер карты мира.");
        }

        string[] rows = new string[height];
        for (int y = 0; y < height; y++) {
            string row = lines[y + 1];
            if (row.Length != width) {
                throw new FormatException("Строка карты не совпадает с заданной шириной.");
            }

            rows[y] = row;
        }

        return new World(rows, width);
    }

    public GameObject FindAt(int x, int y) {
        if (x < 0 || y < 0 || x >= objects.GetLength(1) || y >= objects.GetLength(0)) {
            return null;
        }

        return objects[y, x];
    }

    public string[] GetRows() {
        string[] result = new string[rows.Length];
        for (int y = 0; y < rows.Length; y++) {
            char[] row = rows[y].ToCharArray();
            for (int x = 0; x < row.Length; x++) {
                GameObject target = objects[y, x];
                if (target != null) {
                    row[x] = target.MapSymbol;
                }
            }

            result[y] = new string(row);
        }

        return result;
    }

    private static GameObject createObject(char symbol, int x, int y) {
        switch (symbol) {
            case 'M':
                return new Monster(x, y);
            case 'F':
                return new Campfire(x, y);
            case 'C':
                return new Chest(x, y);
            case 'T':
                return new Trap(x, y);
            default:
                return null;
        }
    }
}
