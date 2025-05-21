namespace Breakout.Blocks;

using DIKUArcade.Entities;

public static class BlockCounter {
    public static int CountDestroyableBlocks(EntityContainer<Block> blocks) {
        int count = 0;
        blocks.Iterate(block => {
            if (block.Type != BlockType.Unbreakable) {
                count++;
            }
        });
        return count;
    }
}