using NUnit.Framework;


[TestFixture]
public class SaveManagerTests
{
    private string testDirectory = null!;
    private string indexPath = null!;
    private string savesDirectory = null!;
    private string backupsDirectory = null!;
    
    [SetUp]
    public void SetUp()
    {
        testDirectory = Path.Combine(Path.GetTempPath(), "SaveManagerTests-" + Guid.NewGuid());
        indexPath = Path.Combine(testDirectory, "index.json");
        savesDirectory = Path.Combine(testDirectory, "saves");
        backupsDirectory = Path.Combine(testDirectory, "backups");

        Directory.CreateDirectory(savesDirectory);
        Directory.CreateDirectory(backupsDirectory);

        File.WriteAllText(indexPath,
            "[{\"name\":\"slot-01\",\"file\":\"save-01.json\",\"updatedAt\":\"2026-04-18T10:15:00\"}]");
        File.WriteAllText(Path.Combine(savesDirectory, "save-01.json"),
            "{\"character\":\"Mira\",\"map\":\"Ashen Coast\",\"position\":{\"x\":128,\"y\":47},\"health\":76,\"inventory\":[\"iron sword\"]}");
    }
    
    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(testDirectory))
        {
            Directory.Delete(testDirectory, true);
        }
    }
    
    [Test]
    public void LoadIndex_ReadsSaveEntry()
    {
        List<SaveEntry> entries = Program.LoadIndex(indexPath)!;

        Assert.That(entries, Has.Count.EqualTo(1));
        Assert.That(entries[0].Name, Is.EqualTo("slot-01"));
        Assert.That(entries[0].FileName, Is.EqualTo("save-01.json"));
    }

    [Test]
    public void FindByName_IsCaseInsensitive()
    {
        List<SaveEntry> entries = Program.LoadIndex(indexPath)!;

        SaveEntry? entry = Program.FindByName(entries, "SLOT-01");

        Assert.That(entry, Is.Not.Null);
        Assert.That(entry!.Name, Is.EqualTo("slot-01"));
    }

    [Test]
    public void FindByName_ReturnsNullWhenSaveDoesNotExist()
    {
        List<SaveEntry> entries = Program.LoadIndex(indexPath)!;

        Assert.That(Program.FindByName(entries, "missing"), Is.Null);
    }
    
    [Test]
    public void LoadSave_ReadsCharacterAndWorldData()
    {
        SaveEntry entry = Program.LoadIndex(indexPath)![0];

        SaveData save = Program.LoadSave(savesDirectory, entry)!;

        Assert.That(save.Character, Is.EqualTo("Mira"));
        Assert.That(save.Map, Is.EqualTo("Ashen Coast"));
        Assert.That(save.Position.X, Is.EqualTo(128));
        Assert.That(save.Position.Y, Is.EqualTo(47));
        Assert.That(save.Health, Is.EqualTo(76));
        Assert.That(save.Inventory, Does.Contain("iron sword"));
    }
    
    [Test]
    public void SaveGame_WritesEditedDataThatCanBeLoadedAgain()
    {
        SaveEntry entry = Program.LoadIndex(indexPath)![0];
        SaveData save = Program.LoadSave(savesDirectory, entry)!;
        save.Map = "Crystal Cavern";
        save.Position.X = 10;
        save.Position.Y = 25;
        save.Health = 50;
        save.Inventory.Add("crystal key");

        Program.SaveGame(savesDirectory, entry, save);
        SaveData loaded = Program.LoadSave(savesDirectory, entry)!;

        Assert.That(loaded.Map, Is.EqualTo("Crystal Cavern"));
        Assert.That(loaded.Position.X, Is.EqualTo(10));
        Assert.That(loaded.Position.Y, Is.EqualTo(25));
        Assert.That(loaded.Health, Is.EqualTo(50));
        Assert.That(loaded.Inventory, Does.Contain("crystal key"));
    }
    
    [Test]
    public void SaveIndex_WritesEntriesThatCanBeLoadedAgain()
    {
        List<SaveEntry> entries = Program.LoadIndex(indexPath)!;
        entries.Add(new SaveEntry
        {
            Name = "manual",
            FileName = "manual.json",
            UpdatedAt = new DateTime(2026, 5, 1, 12, 30, 0)
        });

        Program.SaveIndex(indexPath, entries);
        List<SaveEntry> loaded = Program.LoadIndex(indexPath)!;

        Assert.That(loaded, Has.Count.EqualTo(2));
        Assert.That(loaded[1].Name, Is.EqualTo("manual"));
        Assert.That(loaded[1].UpdatedAt, Is.EqualTo(new DateTime(2026, 5, 1, 12, 30, 0)));
    }
    
    [Test]
    public void CreateBackup_CopiesSaveFile()
    {
        SaveEntry entry = Program.LoadIndex(indexPath)![0];

        Program.CreateBackup(savesDirectory, backupsDirectory, entry);

        string backupPath = Path.Combine(backupsDirectory, entry.FileName);
        Assert.That(File.Exists(backupPath), Is.True);
        Assert.That(File.ReadAllText(backupPath), Is.EqualTo(File.ReadAllText(Path.Combine(savesDirectory, entry.FileName))));
    }
    
    [Test]
    public void RestoreBackup_ReplacesCurrentSaveWithBackup()
    {
        SaveEntry entry = Program.LoadIndex(indexPath)![0];
        Program.CreateBackup(savesDirectory, backupsDirectory, entry);
        File.WriteAllText(Path.Combine(savesDirectory, entry.FileName), "changed");

        Program.RestoreBackup(savesDirectory, backupsDirectory, entry);

        Assert.That(File.ReadAllText(Path.Combine(savesDirectory, entry.FileName)),
            Does.Contain("Ashen Coast"));
    }

    [Test]
    public void DeleteSave_RemovesFileAndIndexEntry()
    {
        List<SaveEntry> entries = Program.LoadIndex(indexPath)!;
        SaveEntry entry = entries[0];

        Program.DeleteSave(savesDirectory, indexPath, entries, entry);

        Assert.That(File.Exists(Path.Combine(savesDirectory, entry.FileName)), Is.False);
        Assert.That(Program.LoadIndex(indexPath), Is.Empty);
    }
}
