namespace BreakoutTests.LevelLoadingTests;

using System.IO;
using Breakout.LevelLoader;
using NUnit.Framework;

[TestFixture]
public class LevelLoadingTests {

    [Test]
    public void LoadLevel_MetaDataDifference() {
        var level = LevelParser.LoadLevel("test_Level_MetaDataDifference");

        Assert.That(level.Metadata.ContainsKey("Name"));
        Assert.That(level.Metadata.ContainsKey("TimeLimit"));
        Assert.That(level.Metadata["Name"], Is.EqualTo("Central Mass"));
        Assert.That(level.Metadata["TimeLimit"], Is.EqualTo("60"));
    }

    [Test]
    public void LoadLevel_MetaDataDifference2() {
        var level2 = LevelParser.LoadLevel("test_Level_MetaDataDifference2");

        Assert.That(level2.Metadata.ContainsKey("Name"));
        Assert.That(level2.Metadata.ContainsKey("TimeLimit"), Is.False);
        Assert.That(level2.Metadata["Name"], Is.EqualTo("Central Mass"));
    }

    [Test]
    public void LoadLevel_MetaDataDifference3() {
        var level3 = LevelParser.LoadLevel("test_Level_MetaDataDifference3");

        Assert.That(level3.Metadata.ContainsKey("Name"));
        Assert.That(level3.Metadata.ContainsKey("TimeLimit"));
        Assert.That(level3.Metadata.ContainsKey("Author"));
        Assert.That(level3.Metadata["Author"], Is.EqualTo("Olafur"));
    }

    [Test]
    public void LoadLevel_StoringDataCorrectly() {
        var level4 = LevelParser.LoadLevel("test_Level_StoringDataCorrectly");

        Assert.That(level4.Map, Is.Not.Null);
        Assert.That(level4.Map.Length, Is.EqualTo(6));
        Assert.That(level4.Map[0], Is.EqualTo("------------"));
        Assert.That(level4.Map[1], Is.EqualTo("------------"));
        Assert.That(level4.Map[2], Is.EqualTo("----#%#%----"));
        Assert.That(level4.Map[3], Is.EqualTo("----#%#%----"));
        Assert.That(level4.Map[4], Is.EqualTo("------------"));
        Assert.That(level4.Map[5], Is.EqualTo("------------"));

        Assert.That(level4.Metadata.ContainsKey("Name"));
        Assert.That(level4.Metadata["Name"], Is.EqualTo("Central Mass"));
        Assert.That(level4.Metadata["TimeLimit"], Is.EqualTo("60"));
        Assert.That(level4.Metadata["Author"], Is.EqualTo("Sven"));

        Assert.That(level4.Legend['#'], Is.EqualTo("red-block.png"));
        Assert.That(level4.Legend['%'], Is.EqualTo("orange-block.png"));
    }

    [Test]
    public void LoadLevel_HandleEmptyFile() {
        string content = File.ReadAllText("test_Level_Empty.txt");
        var level = LevelParser.LoadLevel(content);

        Assert.That(level, Is.Not.Null);
        Assert.That(level.Metadata, Is.Empty);
        Assert.That(level.Legend, Is.Empty);
        Assert.That(level.Map.Length, Is.EqualTo(0));
    }

    [Test]
    public void LoadLevel_HandleInvalidFormat() {
        string content = File.ReadAllText("test_Level_InvalidFormat.txt");
        var level = LevelParser.LoadLevel(content);

        Assert.That(level.Map.Length, Is.EqualTo(0));
        Assert.That(level.Metadata, Is.Empty);
        Assert.That(level.Legend.Count, Is.EqualTo(1));
    }

    [Test]
    public void LoadLevel_HandleInvalidFormat2() {
        string content = File.ReadAllText("test_Level_InvalidFormat2.txt");
        var level = LevelParser.LoadLevel(content);

        Assert.That(level.Metadata, Is.Empty);
        Assert.That(level.Legend, Is.Empty);
        Assert.That(level.Map.Length, Is.EqualTo(0));
    }

    [Test]
    public void LoadLevel_HandleInvalidFormat3() {
        string content = File.ReadAllText("test_Level_InvalidFormat3.txt");
        var level = LevelParser.LoadLevel(content);

        Assert.That(level.Metadata.ContainsKey("Author"), Is.True);
        Assert.That(level.Metadata.ContainsKey("Name"), Is.False);
        Assert.That(level.Metadata.ContainsKey("TimeLimit"), Is.False);
    }

    [Test]
    public void LoadLevel_HandleInvalidFormat4() {
        string content = File.ReadAllText("test_Level_InvalidFormat4.txt");
        var level = LevelParser.LoadLevel(content);

        Assert.That(level.Legend.Count, Is.EqualTo(2));
        Assert.That(level.Legend.ContainsKey('%'));
        Assert.That(level.Legend.ContainsKey('#'));
    }
}
