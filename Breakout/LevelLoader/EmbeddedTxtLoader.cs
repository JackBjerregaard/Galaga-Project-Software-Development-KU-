namespace Breakout.LevelLoader;

using System.IO;
using System.Reflection;

public class EmbeddedTxtLoader : ILevelLoader {
    public Level LoadLevel(string levelFile) {
        var stream = Assembly.GetCallingAssembly().GetManifestResourceStream(levelFile);
        if (stream == null) {
            throw new FileNotFoundException($"Embedded level file not found: {levelFile}");
        }

        using var reader = new StreamReader(stream);
        string content = reader.ReadToEnd();

        return new LevelContentParser().Parse(content);
    }
}