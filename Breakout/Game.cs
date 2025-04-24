namespace Breakout;

using System.Numerics;
using DIKUArcade;
using DIKUArcade.Entities;
using Breakout.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using Breakout.Blocks;
using Breakout.LevelLoader;

public class Game : DIKUGame {
    private GameEventBus gameEventBus;
    private EntityContainer<Block> blocks = new EntityContainer<Block>();
    private Player player;

    public Game(WindowArgs windowArgs) : base(windowArgs) {
        gameEventBus = BreakoutBus.GetBus();

        float playerWidth = 0.13f;
        float centerX = 0.5f - playerWidth / 2.0f;
        float bottomY = 0.1f;

        player = new Player(
            new DynamicShape(new Vector2(centerX, bottomY),
            new Vector2(0.13f, 0.02f)),
            new Image("Breakout.Assets.Images.player.png")
        );

        LoadLevel("central-mass");
    }
    private void LoadLevel(string levelName) {
        var level = LevelParser.loadLevel(levelName);
        blocks = BlocksPlacer.Place(level);
    }

    private void IterateBlocks() {
        blocks.Iterate(block => {
            if (block.IsDead) {
                block.DeleteEntity();
            }
        }
        );
    }

    public override void Render(WindowContext context) {
        player.RenderEntity(context);
        blocks.RenderEntities(context);
    }

    public override void Update() {
        player.Move();
        IterateBlocks();
    }

    public override void KeyHandler(KeyboardAction action, KeyboardKey key) {
        player.KeyHandler(action, key);
    }
}