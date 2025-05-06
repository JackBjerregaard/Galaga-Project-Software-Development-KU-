namespace Breakout.Blocks;

using System.Linq.Expressions;
using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using LevelLoader;
public static class BlocksPlacer {
    public static EntityContainer<Block> Place(Level level) {
        var placedBlocks = new EntityContainer<Block>();
        IBlockFactory blockFactory = new BlockFactory();

        char[][] map = level.Map;
        var legend = level.Legend;
        var metadata = level.Metadata;

        int rows = map.Length;
        int cols = map[0].Length;

        float blockWidth = 1.0f / cols;
        float blockHeight = 1.0f / rows;

        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < map[row].Length; col++) {
                char symbol = map[row][col];
                if (!legend.ContainsKey(symbol))
                    continue;

                Vector2 position = new Vector2(col * blockWidth, 1.0f - (row + 1) * blockHeight);
                Vector2 extent = new Vector2(blockWidth, blockHeight);
                var shape = new StationaryShape(position, extent);

                string imagePath = $"Breakout.Assets.Images.{legend[symbol]}";
                string damagedImagePath = imagePath.Replace(".png", "-damaged.png");

                try {
                    Image image = new Image(imagePath);
                    Image damagedImage = new Image(damagedImagePath);

                    string blockType = getBlockTypeFromMetadata(symbol, metadata);
                    Block block = blockFactory.CreateBlock(shape, image, damagedImage, blockType);

                    placedBlocks.AddEntity(block);
                }
                catch (Exception e) {
                    Console.WriteLine($"Failed to load image(s) for symbol '{symbol}' at ({row},{col}): {e.Message}");
                }

            }
        }
        return placedBlocks;
    }

    private static string getBlockTypeFromMetadata(char symbol, Dictionary<string, string> metadata) {
        foreach (var entry in metadata) {
            if (entry.Value.Length > 0 && entry.Value[0] == symbol) {
                return entry.Key;
            }
        }
        return "Normal";
    }
}

