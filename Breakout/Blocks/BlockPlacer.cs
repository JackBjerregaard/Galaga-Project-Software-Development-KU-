namespace Breakout.Blocks;

using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Reflection;
using Breakout.Blocks;
using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using LevelLoader;

public static class BlocksPlacer {
    public static EntityContainer<Block> Place(Level level) {
        var placedBlocks = new EntityContainer<Block>();
        char[][] map = level.Map;
        var legend = level.Legend;
        int rows = map.Length;
        int cols = map[0].Length;
        float blockWidth = 1.0f / cols;
        float blockHeight = 1.0f / rows;

        for (int row = 0; row < rows; row++) {
            for (int col = 0; col < map[row].Length; col++) {
                char symbol = map[row][col];
                if (!legend.ContainsKey(symbol))
                    continue;


                string imagePath = $"Breakout.Assets.Images.{legend[symbol]}";


                var image = new Image(imagePath);

                Vector2 position = new Vector2(col * blockWidth, 1.0f - (row + 1) * blockHeight);
                Vector2 extent = new Vector2(blockWidth, blockHeight);

                var shape = new StationaryShape(position, extent);
                var block = new Block(shape, image, health: 1, value: 100);
                placedBlocks.AddEntity(block);
            }
        }
        return placedBlocks;
    }
}
