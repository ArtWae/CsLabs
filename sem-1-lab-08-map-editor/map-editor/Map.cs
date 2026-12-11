using System;
using System.IO;

namespace map_editor;

public class Map {
    private Cell[,] cells;
    private Player player;
    private bool playerPlaced;

    public Map(int width, int height) {
        if (width <= 0 || height <= 0) {
            throw new ArgumentException("Размеры карты должны быть положительными.");
        }

        cells = new Cell[height, width];
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                cells[y, x] = new Cell(CellType.Ground);
            }
        }
    }

    public int Width {
        get {
            return cells.GetLength(1);
        }
    }

    public int Height {
        get {
            return cells.GetLength(0);
        }
    }

    public Player Player {
        get {
            if (!playerPlaced) {
                throw new InvalidOperationException("Игрок ещё не размещён.");
            }

            return player;
        }
    }

    public static Map Load(string path) {
        string[] lines = File.ReadAllLines(path);
        if (lines.Length == 0) {
            throw new FormatException("В файле нет карты.");
        }

        string[] size = lines[0].Split('|');
        int width;
        int height;
        if (size.Length != 2 || !int.TryParse(size[0], out width) || !int.TryParse(size[1], out height)
            || width <= 0 || height <= 0 || height != lines.Length - 1) {
            throw new FormatException("Некорректный размер карты.");
        }

        Map map = new Map(width, height);
        for (int y = 0; y < height; y++) {
            string row = lines[y + 1];
            if (row.Length != width) {
                throw new FormatException("Неверная ширина строки карты " + (y + 1) + ".");
            }

            for (int x = 0; x < width; x++) {
                char symbol = row[x];
                Position position = new Position(x, y);
                if (symbol == 'P') {
                    if (map.playerPlaced) {
                        throw new FormatException("На карте может быть только один игрок.");
                    }

                    map.PlacePlayer(position);
                } else {
                    if (!Enum.IsDefined((CellType)symbol)) {
                        throw new FormatException("Неизвестный символ «" + symbol + "».");
                    }

                    map.SetCell(position, (CellType)symbol);
                }
            }
        }

        return map;
    }

    public Cell GetCell(Position position) {
        checkPosition(position);
        return cells[position.getY(), position.getX()];
    }

    public void SetCell(Position position, CellType type) {
        checkPosition(position);
        if (!Enum.IsDefined(type)) {
            throw new ArgumentException("Неизвестный тип клетки.");
        }

        if (type == CellType.Wall && hasPlayerAt(position.getX(), position.getY())) {
            throw new InvalidOperationException("В клетке с игроком нельзя поставить стену.");
        }

        cells[position.getY(), position.getX()] = new Cell(type);
    }

    public void PlacePlayer(Position position) {
        if (GetCell(position).getType() == CellType.Wall) {
            throw new InvalidOperationException("В стену нельзя поставить игрока.");
        }

        player = new Player(position);
        playerPlaced = true;
    }

    public void MovePlayer(Position position) {
        if (!playerPlaced) {
            throw new InvalidOperationException("Сначала разместите игрока.");
        }

        PlacePlayer(position);
    }

    public MapSnapshot CreateSnapshot() {
        return new MapSnapshot(cells, player.Position, playerPlaced);
    }

    public void Restore(MapSnapshot snapshot) {
        cells = snapshot.CopyCells();
        playerPlaced = snapshot.hasPlayer();
        if (playerPlaced) {
            player = new Player(snapshot.PlayerPosition);
        }
    }

    public string[] GetRows() {
        string[] rows = new string[Height];
        for (int y = 0; y < Height; y++) {
            char[] row = new char[Width];
            for (int x = 0; x < Width; x++) {
                if (hasPlayerAt(x, y)) {
                    row[x] = 'P';
                } else {
                    row[x] = (char)cells[y, x].getType();
                }
            }

            rows[y] = new string(row);
        }

        return rows;
    }

    private void checkPosition(Position position) {
        if (position.getX() < 0 || position.getX() >= Width || position.getY() < 0 || position.getY() >= Height) {
            throw new ArgumentOutOfRangeException("position", "Координаты за пределами карты.");
        }
    }

    private bool hasPlayerAt(int x, int y) {
        if (!playerPlaced) {
            return false;
        }

        Position position = player.Position;
        return position.getX() == x && position.getY() == y;
    }
}
