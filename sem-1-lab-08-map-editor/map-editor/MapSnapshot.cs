using System;

namespace map_editor;

public class MapSnapshot {
    private Cell[,] cells;
    private Position playerPosition;
    private bool playerPlaced;

    public MapSnapshot(Cell[,] cells, Position playerPosition, bool playerPlaced) {
        this.cells = (Cell[,])cells.Clone();
        this.playerPosition = playerPosition;
        this.playerPlaced = playerPlaced;
    }

    public Position PlayerPosition {
        get {
            if (!playerPlaced) {
                throw new InvalidOperationException("В снимке нет игрока.");
            }

            return playerPosition;
        }
    }

    public bool hasPlayer() {
        return playerPlaced;
    }

    public Cell[,] CopyCells() {
        return (Cell[,])cells.Clone();
    }
}
