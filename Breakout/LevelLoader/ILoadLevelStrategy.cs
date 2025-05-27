namespace Breakout.LevelLoader;

public interface ILevelLoader {
    Level LoadLevel(string levelIdentifier);
}