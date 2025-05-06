namespace Breakout.States;

using System.Numerics;
using Breakout;
using Breakout.Blocks;
using Breakout.Entities;
using Breakout.LevelLoader;
using Breakout.PlayerRewards;
using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;

public class GameRunning : IGameState {
    private GameEventBus gameEventBus;
    private EntityContainer<Block> blocks = new EntityContainer<Block>();
    private Player player;
    private StateMachine stateMachine;
    private PointsManager pointsManager;
    private PointsDisplay pointsDisplay;
    private Ball ball;
    private bool debugging = true;

    public GameRunning(StateMachine stateMachine) /* : base(windowArgs)  */{
        this.stateMachine = stateMachine;

        gameEventBus = BreakoutBus.GetBus();

        float playerWidth = 0.13f;
        float centerX = 0.5f - playerWidth / 2.0f;
        float bottomY = 0.1f;

        player = new Player(
            new DynamicShape(new Vector2(centerX, bottomY),
            new Vector2(0.13f, 0.02f)),
            new Image("Breakout.Assets.Images.player.png")
        );

        float ballSize = 0.03f; //TODO: Refactor to rely on player position instead of hardcoded to center
        Vector2 ballposition = new Vector2(0.5f - ballSize / 2, 0.15f);
        var ballshape = new DynamicShape(ballposition, new Vector2(ballSize, ballSize));
        ball = new Ball(ballshape, new Image("Breakout.Assets.Images.ball2.png"));

        pointsManager = new PointsManager();

        var shape = new StationaryShape(new Vector2(0.31f, 0.92f), new Vector2(0.40f, 0.08f));
        var backgroundImage = new Image("Breakout.Assets.Images.emptyPoint.png");
        pointsDisplay = new PointsDisplay(pointsManager, backgroundImage, shape);


        LoadLevel(LevelManager.GetCurrentLevel());
        ;
    }
    private void LoadLevel(string? levelPath) {
        if (levelPath == null) {
            LevelManager.ResetLevels();
            stateMachine.ActiveState = new MainMenu(stateMachine);
            return;
        }
        var level = LevelParser.LoadLevel(levelPath);
        blocks = BlocksPlacer.Place(level);
    }



    public void Render(WindowContext context) {
        player.RenderEntity(context);
        blocks.RenderEntities(context);
        pointsDisplay.Render(context);
        ball.RenderEntity(context);
    }

    public void Update() {
        player.Move();
        pointsDisplay.Update();

        ball.FollowPaddle(player);

        ball.Move();
        ball.PlayerCollision(player);
        ball.BlockCollision(blocks, pointsManager);

    }

    public void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        player.KeyHandler(action, key);
        if (action == KeyboardAction.KeyPress && key == KeyboardKey.Escape) {
            stateMachine.ActiveState = new GamePaused(stateMachine);
        }
        if (action == KeyboardAction.KeyPress && key == KeyboardKey.N) {
            LoadLevel(LevelManager.LoadNextLevel());
        }
        if (action == KeyboardAction.KeyPress && key == KeyboardKey.Space) {
            ball.Launch();
        }
    }
}