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
}