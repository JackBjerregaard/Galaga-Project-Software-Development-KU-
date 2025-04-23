namespace BreakoutTests;

using NUnit.Framework;
using Breakout.LevelLoader;
using System.Collections.Generic;

[TestFixture]
public class LevelLoadingTests {

    [Test]
    public void ParseLevel_MetaDataDifference() {

        // Creating data structure
        string levelContent = @"
        Map:
        ------------
        ------------
        ----#%#%----
        ----#%#%----
        ------------
        ------------
        Map/
        Meta:
        Name: Central Mass
        TimeLimit: 60
        Meta/
        Legend:
        #) red-block.png
        %) orange-block.png
        Legend/";

        var level = LevelParser.ParseLevelContent(levelContent);

        Assert.That(level.Metadata.ContainsKey("Name"));
        Assert.That(level.Metadata.ContainsKey("TimeLimit"));
        Assert.That(level.Metadata["Name"], Is.EqualTo("Central Mass"));
        Assert.That(level.Metadata["TimeLimit"], Is.EqualTo("60"));
    }

    [Test]
    // Same as ParseLevel_MetaDataDifference but with a missing "TimeLimit"
    public void ParseLevel_MetaDataDifference2() {
        
        string levelContent2 = @"
        Map:
        ------------
        ------------
        ----#%#%----
        ----#%#%----
        ------------
        ------------
        Map/
        Meta:
        Name: Central Mass
        Meta/
        Legend:
        #) red-block.png
        %) orange-block.png
        Legend/";
        
        var level2 = LevelParser.ParseLevelContent(levelContent2);

        Assert.That(level2.Metadata.ContainsKey("Name"));
        Assert.That(level2.Metadata.ContainsKey("TimeLimit"), Is.False); // TimeLimit is missing
        Assert.That(level2.Metadata["Name"], Is.EqualTo("Central Mass"));
    }

    [Test]
    // Same as ParseLevel_MetaDataDifference but with an additional metadata field "Author"
    public void ParseLevel_MetaDataDifference3() {
        string levelContent3 = @"
        Map:
        ------------
        ------------
        ----#%#%----
        ----#%#%----
        ------------
        ------------
        Map/
        Meta:
        Name: Central Mass
        TimeLimit: 60
        Author: John Doe
        Meta/
        Legend:
        #) red-block.png
        %) orange-block.png
        Legend/";

        var level3 = LevelParser.ParseLevelContent(levelContent3);

        Assert.That(level3.Metadata.ContainsKey("Name"));
        Assert.That(level3.Metadata.ContainsKey("TimeLimit"));
        Assert.That(level3.Metadata.ContainsKey("Author"));
        Assert.That(level3.Metadata["Author"], Is.EqualTo("John Doe"));
    }

    [Test]
    // Testing to make sure that data structures is the same when reading it
    public void ParseLevel_StoringDataCorrectly() {
        string levelContent4 = @"
        Map:
        ------------
        ------------
        ----#%#%----
        ----#%#%----
        ------------
        ------------
        Map/
        Meta:
        Name: Central Mass
        TimeLimit: 60
        Author: Sven
        Meta/
        Legend:
        #) red-block.png
        %) orange-block.png
        Legend/";

        var level4 = LevelParser.ParseLevelContent(levelContent4);

        // Checking for Map structure
        Assert.That(level4.Map, Is.Not.Null);
        Assert.That(level4.Map.Length, Is.EqualTo(6));
        Assert.That(level4.Map[0], Is.EqualTo("------------"));
        Assert.That(level4.Map[1], Is.EqualTo("------------"));
        Assert.That(level4.Map[2], Is.EqualTo("----#%#%----"));
        Assert.That(level4.Map[3], Is.EqualTo("----#%#%----"));
        Assert.That(level4.Map[4], Is.EqualTo("------------"));
        Assert.That(level4.Map[5], Is.EqualTo("------------"));

        // Checking for the expected structure of map
        Assert.That(level4.Metadata, Is.Not.Null);
        Assert.That(level4.Metadata.ContainsKey("Name"));
        Assert.That(level4.Metadata["Name"], Is.EqualTo("Central Mass"));
        Assert.That(level4.Metadata.ContainsKey("TimeLimit"));
        Assert.That(level4.Metadata["TimeLimit"], Is.EqualTo("60"));
        Assert.That(level4.Metadata.ContainsKey("Author"));
        Assert.That(level4.Metadata["Author"], Is.EqualTo("Sven"));
        
        // Check the Legend structure
        Assert.That(level4.Legend, Is.Not.Null);
        Assert.That(level4.Legend.ContainsKey('#'));
        Assert.That(level4.Legend['#'], Is.EqualTo("red-block.png"));
        Assert.That(level4.Legend.ContainsKey('%')); 
        Assert.That(level4.Legend['%'], Is.EqualTo("orange-block.png"));
    }

    [Test]
    // Testing handling of empty files
    public void ParseLevel_HandleEmptyFile() {
        string emptyLevelContent = "";

        var level = LevelParser.ParseLevelContent(emptyLevelContent);

        Assert.That(level, Is.Not.Null);
        Assert.That(level.Metadata, Is.Empty);
        Assert.That(level.Legend, Is.Empty);
        Assert.That(level.Map.Length, Is.EqualTo(0));
    }

    [Test]
    // Testing for invalid format with missing end markers
    public void ParseLevel_HandleInvalidFormat() {
        string content = @"
        Map:
        ---#---
        ---#---

        Meta:
        Name: Test Level
        TimeLimit: 60

        Legend:
        #) block.png
        Legend/
    ";

        var level = LevelParser.ParseLevelContent(content);

        Assert.That(level.Map.Length, Is.EqualTo(0), "Map should be empty due to missing end marker.");
        Assert.That(level.Metadata, Is.Empty, "Metadata should be empty due to missing end marker.");
        Assert.That(level.Legend.Count, Is.EqualTo(1));
    }

    [Test]
    // Testing for invalid format with just a string
    public void ParseLevel_HandleInvalidFormat2() {
        
        string content = "This is just a normal text string.";

        
        var level = LevelParser.ParseLevelContent(content);

        
        Assert.That(level.Metadata, Is.Empty);
        Assert.That(level.Legend, Is.Empty);
        Assert.That(level.Map.Length, Is.EqualTo(0));
    }

    [Test]
    // Testing for invalid format for metadata
    public void ParseLevel_HandleInvalidFormat3() {
        string content = @"
        Meta:
        Name=Test Level
        TimeLimit
        Author: David
        Meta/
        ";

        var level = LevelParser.ParseLevelContent(content);

        Assert.That(level.Metadata.ContainsKey("Author"), Is.True);
        Assert.That(level.Metadata.ContainsKey("Name"), Is.False, "Invalid format with '=' should be ignored.");
        Assert.That(level.Metadata.ContainsKey("TimeLimit"), Is.False, "Missing colon should be ignored.");
    }

    [Test]
    // Testing for invalid format for legend entries
    public void ParseLevel_HandleInvalidFormat4() {
        string content = @"
            Legend:
            * red.png       
            #) blue.png     
            %) green.png
            Legend/
        ";

        var level = LevelParser.ParseLevelContent(content);

        Assert.That(level.Legend.Count, Is.EqualTo(2), "Only valid legend line should be parsed.");
        Assert.That(level.Legend.ContainsKey('%'), Is.True);
        Assert.That(level.Legend.ContainsKey('#'), Is.True);
    }
}

