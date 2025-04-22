namespace Breakout.LevelLoader; 

using System.Reflection;
using System.IO;


public class Level {
        public char[][] Map { get; }
        public Dictionary<string, string> Metadata { get; }
        public Dictionary<char, string> Legend { get; }

        public Level(char[][] map, Dictionary<string, string> metadata, Dictionary<char, string> legend) {
            Map = map;
            Metadata = metadata;
            Legend = legend;
        }
}