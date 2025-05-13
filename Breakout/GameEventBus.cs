namespace Breakout;

using System.IO;
using System.Reflection;
using DIKUArcade.Events;

public sealed class BreakoutBus {
    private static GameEventBus? instance = null;
    private BreakoutBus() {
    }
    public static GameEventBus GetBus() {
        if (instance == null) {
            instance = new GameEventBus();
        }
        return instance;
    }

    public static void ResetBus() {
        instance = new GameEventBus();
    }

    public static string ReadEmbeddedResource(string resourceName) {
        var assembly = Assembly.GetCallingAssembly();
        using (var stream = assembly.GetManifestResourceStream(resourceName)) {
            if (stream == null) {
                throw new FileNotFoundException($"Resource '{resourceName}' not found.");
            }
            using (var reader = new StreamReader(stream)) {
                return reader.ReadToEnd();
            }
        }
    }
}