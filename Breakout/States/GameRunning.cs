namespace Breakout.States;

using System.Numerics;
using Breakout;
using Breakout.Blocks;
using Breakout.Entities;
using Breakout.LevelLoader;
using Breakout.PlayerRewards;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using Breakout.Timers;
using Breakout.GameComponents;


public class GameRunning : IGameState {
    private GameEventBus gameEventBus;
    private EntityContainer<Block> blocks = new EntityContainer<Block>();
    private Player player;
    private StateMachine stateMachine;
    private PointsManager pointsManager;
    private PointsDisplay pointsDisplay;
    private Ball ball;
    private int levelTime;

    private bool debugging = true;
    private Text timerText;
    private Text livesText;
    private Lives livesHandler;
    private LevelTimer? timer;
    private bool gameStarted = false;
    private bool previousBallState = true;
    private PowerUpManager powerUpManager;

    public GameRunning(StateMachine stateMachine){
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

        float ballSize = 0.03f;
        Vector2 ballposition = new Vector2(0.5f - ballSize / 2, 0.15f);
        var ballshape = new DynamicShape(ballposition, new Vector2(ballSize, ballSize));
        ball = new Ball(ballshape, new Image("Breakout.Assets.Images.ball2.png"));

        pointsManager = new PointsManager();

        var shape = new StationaryShape(new Vector2(0.31f, 0.935f), new Vector2(0.40f, 0.04f));
        var backgroundImage = new Image("Breakout.Assets.Images.emptyPoint.png");
        pointsDisplay = new PointsDisplay(pointsManager, backgroundImage, shape);

        LoadLevel(LevelManager.GetCurrentLevel());

        timerText = new Text($"Time: {0}", new Vector2(0.05F, 0.95F), 0.40f);
        timerText.SetColor(255, 255, 255);

        livesHandler = new Lives(3);
        livesText = new Text($"Lives: {livesHandler.GetLives()}", new Vector2(0.80F, 0.95F), 0.40f);
        livesText.SetColor(255, 255, 255);

        powerUpManager = new PowerUpManager();
    }
    private void LoadLevel(string? levelPath) {
        if (levelPath == null) {
            LevelManager.ResetLevels();
            stateMachine.ActiveState = new MainMenu(stateMachine);
            return;
        }
        var level = LevelParser.LoadLevel(levelPath);
        blocks = BlocksPlacer.Place(level);

        if (level.Metadata.ContainsKey("Time")) {
            levelTime = int.Parse(level.Metadata["Time"]);
            timer = new LevelTimer(levelTime);
        }
        else {
            timer = null;
        }
    }
    public void ResumeTimer() {
        timer?.Resume();
    }
    public void PauseTimer() {
        timer?.Pause();
    }


    private void CheckLives() {
    if (!gameStarted) return;
    if (!ball.IsActive && !livesHandler.IsPlayerDead()) {
        if (!livesHandler.HandleLivesLost(ball.IsActive)) {
            LevelManager.ResetLevels();
            stateMachine.SwitchState(GameStateType.MainMenu);
        } else {
            livesHandler.ResetLife();
            livesText.SetText($"Lives: {livesHandler.GetLives()}");
            ball.ResetPosition();
        }
    }
}



    public void Render(WindowContext context) {
        player.RenderEntity(context);
        blocks.RenderEntities(context);
        pointsDisplay.Render(context);
        ball.RenderEntity(context);
        timerText.Render(context);
        livesText.Render(context);
        powerUpManager.Render(context);
    }

    public void Update() {
        player.Move();
        pointsDisplay.Update();

        ball.FollowPaddle(player);

        ball.Move();
        ball.PlayerCollision(player);
        ball.BlockCollision(blocks, pointsManager);

        gameEventBus.ProcessEvents();

        if (timer != null && timer.IsExpired()) {
            stateMachine.SwitchState(GameStateType.MainMenu);
        }

        if (timer != null) {
            timerText.SetText($"Time: {timer.GetRemainingSeconds()}");
        }

        if(previousBallState && !ball.IsActive){
            CheckLives();
        }
        previousBallState = ball.IsActive;

        powerUpManager.Update(player);
    }

    public void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        player.KeyHandler(action, key);
        if (action == KeyboardAction.KeyPress && key == KeyboardKey.Escape) {
            PauseTimer();
            stateMachine.SwitchState(GameStateType.GamePaused);
        }
        if (action == KeyboardAction.KeyPress && key == KeyboardKey.N) {
            LoadLevel(LevelManager.LoadNextLevel());
        }
        if (action == KeyboardAction.KeyPress && key == KeyboardKey.Space) {
            if (!ball.IsActive) {
                ball.Launch();
                gameStarted = true;
            }
        }
    }
}