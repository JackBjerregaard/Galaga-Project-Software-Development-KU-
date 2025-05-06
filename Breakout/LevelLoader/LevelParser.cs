namespace Breakout.LevelLoader;

using System.IO;
using System.Reflection;


public static class LevelParser {
    public static Level LoadLevel(string levelFile) {
        try {
            var stream = Assembly.GetCallingAssembly().GetManifestResourceStream(levelFile);

            if (stream == null) {
                throw new FileNotFoundException($"Embedded level file not found: {levelFile}");
            }

            string content;
            using (StreamReader reader = new StreamReader(stream)) {
                content = reader.ReadToEnd();
            }

            return parseLevelContent(content);
        } catch (FileNotFoundException fnfEx) {
            Console.WriteLine($"[ERROR] {fnfEx.Message}");
            throw;
        } catch (Exception ex) {
            Console.WriteLine($"[ERROR] Failed to load or parse level file '{levelFile}': {ex.Message}");
            throw;
        }
    }
    private static Level parseLevelContent(string content) {
        char[][] map = ParseMapSection(extractSection(content, "Map:", "Map/"));
        Dictionary<string, string> metadata = ParseMetadataSection(extractSection(content, "Meta:", "Meta/"));
        Dictionary<char, string> legend = ParseLegendSection(extractSection(content, "Legend:", "Legend/"));
        return new Level(map, metadata, legend);
    }

    private static string extractSection(string content, string startMarker, string endMarker) {

        if (string.IsNullOrEmpty(content) || string.IsNullOrEmpty(startMarker) || string.IsNullOrEmpty(endMarker)) {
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

    private static char[][] ParseMapSection(string mapSection) {

        var lines = mapSection.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);


        char[][] map = new char[lines.Length][];

        for (int row = 0; row < lines.Length; row++) {
            string line = lines[row].Trim();
            map[row] = line.ToCharArray();
        }
        return map;
    }
    private static Dictionary<string, string> ParseMetadataSection(string metaSection) {
        var lines = metaSection.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        var metadata = new Dictionary<string, string>();

        foreach (var line in lines) {
            if (string.IsNullOrWhiteSpace(line) || !line.Contains(':'))
                continue;

            var parts = line.Split(':', 2);

            string key = parts[0].Trim();
            string value = parts[1].Trim();

            if (!metadata.ContainsKey(key)) {
                metadata.Add(key, value);
            }
        }
        return metadata;
    }

    private static Dictionary<char, string> ParseLegendSection(string legendSection) {
        var legend = new Dictionary<char, string>();
        var lines = legendSection.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines) {
            var parts = line.Split(")", 2);
            if (parts.Length == 2) {
                char symbol = parts[0].Trim()[0];
                string imagePath = parts[1].Trim();
                legend[symbol] = imagePath;
            }
        }
        return legend;
    }

}