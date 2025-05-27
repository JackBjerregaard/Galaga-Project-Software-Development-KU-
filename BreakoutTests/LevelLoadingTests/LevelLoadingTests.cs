namespace BreakoutTests.LevelLoadingTests;

using System.IO;
using Breakout.LevelLoader;
using NUnit.Framework;

[TestFixture]
public class LevelLoadingTests {
    private ILevelLoader loader;
    [SetUp]
    public void SetUp() {
        loader = new EmbeddedTxtLoader();
    }

    [Test]
    public void LoadLevel_MetaDataDifference() {
        // Should parse multiple metadata fields correctly
        var level = loader.LoadLevel("BreakoutTests.Assets.Levels.test_Level_MetaDataDifference.txt");

        Assert.That(level.Metadata.ContainsKey("Name"));
        Assert.That(level.Metadata.ContainsKey("TimeLimit"));
        Assert.That(level.Metadata["Name"], Is.EqualTo("Central Mass"));
        Assert.That(level.Metadata["TimeLimit"], Is.EqualTo("60"));
    }

    [Test]
    public void LoadLevel_MetaDataDifference2() {
        // Should handle missing optional metadata fields
        var level2 = loader.LoadLevel("BreakoutTests.Assets.Levels.test_Level_MetaDataDifference2.txt");

        Assert.That(level2.Metadata.ContainsKey("Name"));
        Assert.That(level2.Metadata.ContainsKey("TimeLimit"), Is.False);
        Assert.That(level2.Metadata["Name"], Is.EqualTo("Central Mass"));
    }

    [Test]
    public void LoadLevel_MetaDataDifference3() {
        // Should parse additional metadata fields if present
        var level3 = loader.LoadLevel("BreakoutTests.Assets.Levels.test_Level_MetaDataDifference3.txt");

        Assert.That(level3.Metadata.ContainsKey("Name"));
        Assert.That(level3.Metadata.ContainsKey("TimeLimit"));
        Assert.That(level3.Metadata.ContainsKey("Author"));
        Assert.That(level3.Metadata["Author"], Is.EqualTo("Olafur"));
    }

    [Test]
    public void LoadLevel_StoringDataCorrectly() {
        // Should parse map, metadata, and legend correctly and fully
        var level4 = loader.LoadLevel("BreakoutTests.Assets.Levels.test_Level_StoringDataCorrectly.txt");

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
        // Should return empty map, metadata, and legend for empty file
        var level = loader.LoadLevel("BreakoutTests.Assets.Levels.test_Level_Empty.txt");

        Assert.That(level, Is.Not.Null);
        Assert.That(level.Metadata, Is.Empty);
        Assert.That(level.Legend, Is.Empty);
        Assert.That(level.Map.Length, Is.EqualTo(0));
    }

    [Test]
    public void LoadLevel_HandleInvalidFormat() {
        // Should tolerate partial formatting errors (missing sections)
        var level = loader.LoadLevel("BreakoutTests.Assets.Levels.test_Level_InvalidFormat.txt");

        Assert.That(level.Map.Length, Is.EqualTo(0));
        Assert.That(level.Metadata, Is.Empty);
        Assert.That(level.Legend.Count, Is.EqualTo(1));
    }

    [Test]
    public void LoadLevel_HandleInvalidFormat2() {
        // Should return empty level when format is completely invalid
        var level = loader.LoadLevel("BreakoutTests.Assets.Levels.test_Level_InvalidFormat2.txt");

        Assert.That(level.Metadata, Is.Empty);
        Assert.That(level.Legend, Is.Empty);
        Assert.That(level.Map.Length, Is.EqualTo(0));
    }

    [Test]
    public void LoadLevel_HandleInvalidFormat3() {
        // Should load level with incomplete metadata
        var level = loader.LoadLevel("BreakoutTests.Assets.Levels.test_Level_InvalidFormat3.txt");

        Assert.That(level.Metadata.ContainsKey("Author"), Is.True);
        Assert.That(level.Metadata.ContainsKey("Name"), Is.False);
        Assert.That(level.Metadata.ContainsKey("TimeLimit"), Is.False);
    }

    [Test]
    public void LoadLevel_HandleInvalidFormat4() {
        // Should parse legend correctly even if other sections fail
        var level = loader.LoadLevel("BreakoutTests.Assets.Levels.test_Level_InvalidFormat4.txt");

        Assert.That(level.Legend.Count, Is.EqualTo(2));
        Assert.That(level.Legend.ContainsKey('%'));
        Assert.That(level.Legend.ContainsKey('#'));
    }
    [Test]
    public void LoadLevel_ThrowsFileNotFoundException_ForMissingFile() {
        // Should throw exception if file does not exist
        Assert.Throws<FileNotFoundException>(() => {
            loader.LoadLevel("BreakoutTests.Assets.Levels.non_existent.txt");
        });
    }
}
