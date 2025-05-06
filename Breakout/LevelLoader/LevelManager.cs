namespace Breakout.LevelLoader;

using System.Data;

public static class LevelManager {
    private static List<String> levelPaths = new List<string> {
        "Breakout.Assets.Levels.level1.txt",
        "Breakout.Assets.Levels.level2.txt",
        "Breakout.Assets.Levels.level3.txt",
        "Breakout.Assets.Levels.level4.txt"
    };
    private static int currentIndex = 0;

    public static string? LoadNextLevel() {
        currentIndex++;
        if (currentIndex < levelPaths.Count) {
            return levelPaths[currentIndex];
        }
        return null;
    }

    public static string? GetCurrentLevel() {
        if (currentIndex < levelPaths.Count) {
            return levelPaths[currentIndex];
        }
        return null;
    }

    public static void ResetLevels() {
        currentIndex = 0;
    }


}