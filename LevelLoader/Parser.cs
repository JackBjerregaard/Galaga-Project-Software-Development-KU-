namespace LevelLoader;

using System.Reflection;
using System.IO;


// Main function to call from your game
public class LevelParser
{
    public static Level loadLevel(string levelName)
    {
        // Build the resource path using the level name
        string resourcePath = $"Breakout.Assets.Levels.{levelName}.txt";

        // Get the resource stream
        var stream = Assembly.GetCallingAssembly().GetManifestResourceStream(resourcePath);

        if (stream == null)
        {
            throw new FileNotFoundException($"Level file not found: {resourcePath}");
        }

        // Read the content
        string content = StreamToString(stream);

        return ParseLevelContent(content);
    }

    // Helper method to convert a stream to a string
    private static string StreamToString(Stream stream)
    {
        using (StreamReader reader = new StreamReader(stream))
        {
            return reader.ReadToEnd();
        }
    }

    // Helper function to parse the raw content
    private static Level ParseLevelContent(string content)
    {
        // Splits content into sections and parses each one
        // This is a placeholder - you'll need to implement this based on your level format
        char[][] map = ParseMapSection(ExtractSection(content, "Map:", "Map/"));
        Dictionary<string, string> metadata = ParseMetadataSection(ExtractSection(content, "Meta:", "Meta/"));
        Dictionary<string, string> legend = ParseLegendSection(ExtractSection(content, "Legend:", "Legend/"));
        return new Level(map,metadata,legend);
    }

    // Helper for extracting sections from content
    private static string ExtractSection(string content, string startMarker, string endMarker)
    {
        // Returns the text between startMarker and endMarker
        int startIndex = content.IndexOf(startMarker);
        int endIndex = content.IndexOf(startMarker);
        startIndex += startMarker.Length;

        string section = content.Substring(startIndex, endIndex - startIndex);
        return section.Trim();
    }

    // Parse each section into appropriate structures
    private static char[][] ParseMapSection(string mapSection)
    {

        var lines = mapSection.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);


        char[][] map = new char[lines.Length][];

        for (int row = 0; row < lines.Length; row++)
        {
            string line = lines[row].Trim();
            map[row] = line.ToCharArray();
        }
        return map;
    }
    private static Dictionary<string, string> ParseMetadataSection(string metaSection)
    {
        // Converts the metadata into key-value pairs
        var lines = metaSection.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        var metadata = new Dictionary<string, string>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || !contains(':')) continue;

            var parts = line.Split(':', 2);

            string key = parts[0].Trim();
            string value = parts[1].Trim();

            if (!metadata.ContainsKey(key))
            {
                metadata.Add(key, value);
            }
        }
        return metadata;
    }

    private static Dictionary<char, string> ParseLegendSection(string legendSection)
    {
        var legend = new Dictionary<char, string>();
        var lines = legendSection.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            var parts = line.Split(")", 2);
            if (parts.Length == 2)
            {
                char symbol = parts[0][0];
                string imagePath = parts[1].Trim();
                legend[symbol] = imagePath;
            }


        }

    }
}