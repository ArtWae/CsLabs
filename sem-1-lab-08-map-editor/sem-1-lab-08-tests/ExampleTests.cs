using System;
using System.IO;
using NUnit.Framework;
using map_editor;

public class MapTests {
    [Test]
    public void Restore_ReturnsSavedPlayerPosition() {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "map.txt");
        Map map = Map.Load(path);
        MapSnapshot snapshot = map.CreateSnapshot();
        Position target = new Position(2, 2);

        map.MovePlayer(target);
        Assert.That(map.Player.Position, Is.EqualTo(target));

        map.Restore(snapshot);
        Assert.That(map.Player.Position, Is.EqualTo(snapshot.PlayerPosition));
    }

    [Test]
    public void Restore_DoesNotChangeOtherSnapshots() {
        Map map = new Map(2, 2);
        Position position = new Position(1, 1);
        MapSnapshot first = map.CreateSnapshot();
        map.SetCell(position, CellType.Water);
        MapSnapshot second = map.CreateSnapshot();

        map.PlacePlayer(new Position(0, 0));
        map.Restore(first);
        Assert.Throws<InvalidOperationException>(() => map.MovePlayer(new Position(0, 0)));
        Assert.That(map.GetCell(position).getType(), Is.EqualTo(CellType.Ground));
        map.SetCell(position, CellType.Wall);

        map.Restore(second);
        Assert.That(map.GetCell(position).getType(), Is.EqualTo(CellType.Water));
        map.Restore(first);
        Assert.That(map.GetCell(position).getType(), Is.EqualTo(CellType.Ground));
    }

    [Test]
    public void MovePlayer_RejectsWallAndKeepsPosition() {
        Map map = new Map(2, 2);
        Position start = new Position(0, 0);
        Position wall = new Position(1, 1);
        map.PlacePlayer(start);
        map.SetCell(wall, CellType.Wall);

        Assert.Throws<InvalidOperationException>(() => map.MovePlayer(wall));
        Assert.That(map.Player.Position, Is.EqualTo(start));
    }
}
