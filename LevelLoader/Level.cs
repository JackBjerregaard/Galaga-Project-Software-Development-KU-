namespace LevelLoader;

using System.Reflection;
using System.IO;


// Main function to call from your game
public class Level {
        public char[][] Map { get; }
        public Dictionary<string, string> Metadata { get; }
        public Dictionary<char, string> Legend { get; }

        // Constructor
        public Level(char[][] map, Dictionary<string, string> metadata, Dictionary<char, string> legend) {
            Map = map;
            Metadata = metadata;
            Legend = legend;
        }
}