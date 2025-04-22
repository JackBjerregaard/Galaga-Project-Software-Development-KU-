namespace Breakout.LevelLoader;

using System.Reflection;
using System.IO;


public class LevelParser
{
    public static Level loadLevel(string levelName)
    {
        string resourcePath = $"Breakout.Assets.Levels.{levelName}.txt";

        var stream = Assembly.GetCallingAssembly().GetManifestResourceStream(resourcePath);

        if (stream == null)
        {
            throw new FileNotFoundException($"Level file not found: {resourcePath}");
        }

        string content = StreamToString(stream);

        return ParseLevelContent(content);
    }

    private static string StreamToString(Stream stream)
    {
        using (StreamReader reader = new StreamReader(stream))
        {
            return reader.ReadToEnd();
        }
    }
    public static Level ParseLevelContent(string content)
    {
        char[][] map = ParseMapSection(ExtractSection(content, "Map:", "Map/"));
        Dictionary<string, string> metadata = ParseMetadataSection(ExtractSection(content, "Meta:", "Meta/"));
        Dictionary<char, string> legend = ParseLegendSection(ExtractSection(content, "Legend:", "Legend/"));
        return new Level(map,metadata,legend);
    }

    private static string ExtractSection(string content, string startMarker, string endMarker)
    {   

        if (string.IsNullOrEmpty(content) || string.IsNullOrEmpty(startMarker) || string.IsNullOrEmpty(endMarker)){
            return string.Empty;    
        }
        int startIndex = content.IndexOf(startMarker);
        if (startIndex == -1) {
            return string.Empty;
        }

        int endIndex = content.IndexOf(endMarker);
        if (endIndex == -1 || endIndex <= startIndex) {
            return string.Empty;
        }

        startIndex += startMarker.Length;

        string section = content.Substring(startIndex, endIndex - startIndex);
        return section.Trim();
    }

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
        var lines = metaSection.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        var metadata = new Dictionary<string, string>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line) || !line.Contains(':')) continue;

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

    private static Dictionary<char, string> ParseLegendSection(string legendSection) {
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
        return legend;
    }

}