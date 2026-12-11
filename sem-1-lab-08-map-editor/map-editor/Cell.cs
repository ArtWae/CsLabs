namespace map_editor;

public enum CellType {
    Ground = '.',
    Wall = '#',
    Water = 'W',
    Lava = '^'
}

public struct Cell {
    private CellType type;

    public Cell(CellType type) {
        this.type = type;
    }

    public CellType getType() {
        return type;
    }
}
