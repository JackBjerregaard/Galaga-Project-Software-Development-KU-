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
using Breakout.Handlers;
using Breakout.GameComponents.Hazards;
using Breakout.Events;
using Breakout.Utilities;

public class GameRunning : IGameState {
    private GameEventBus gameEventBus;
    private EntityContainer<Block> blocks = new EntityContainer<Block>();
    private Player player;
    private StateMachine stateMachine;
    private PointsManager pointsManager;
    public PointsManager points => pointsManager;
    private PointsDisplay pointsDisplay;
    private EntityContainer<Ball> balls;
    private int levelTime;
    private Text timerText;
    private Text livesText;
    private Lives livesHandler;
    private LevelTimer? timer;
    private bool gameStarted = false;
    private FallingEntityManager fallingEntityManager;
    private float timeSinceLastLifeLoss = 0f;

    public GameRunning(StateMachine stateMachine) {
        this.stateMachine = stateMachine;

        gameEventBus = BreakoutBus.GetBus();

        gameEventBus.Subscribe<LoseLifeEvent>(OnLoseLifeEvent);

        gameEventBus.Subscribe<SlownessEvent>(OnSlownessEvent);

        gameEventBus.Subscribe<ReduceTimeEvent>(OnReduceTimeEvent);

        float playerWidth = 0.13f;
        float centerX = 0.5f - playerWidth / 2.0f;
        float bottomY = 0.1f;

        player = new Player(
            new DynamicShape(new Vector2(centerX, bottomY),
            new Vector2(0.13f, 0.02f)),
            new Image("Breakout.Assets.Images.player.png")
        );

        balls = new EntityContainer<Ball>();

        CreateBall();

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

        fallingEntityManager = new FallingEntityManager();
        HazardHandler.Player = player;
        if (timer != null) {
            HazardHandler.Timer = timer;
        } else {
            Console.WriteLine("[GameRunning] Warning: Timer not initialized. Hazard effects may fail.");
        }

        PowerUpHandler.Player = player;
        PowerUpHandler.balls = balls;
        PowerUpHandler.Timer = timer;
        PowerUpHandler.LivesHandler = livesHandler;

        gameEventBus.Subscribe<PowerUpCollectedEvent>(PowerUpHandler.HandlePowerUpCollected);
        gameEventBus.Subscribe<PowerUpDeactivateEvent>(PowerUpHandler.ProcessPowerUpDeactivate);
    }

    private void CreateBall() {
        balls.AddEntity(BallFactory.CreateBall());
    }

    private void LoadLevel(string? levelPath) {
        if (levelPath == null) {
            LevelManager.ResetLevels();
            var data = new GameOverData(pointsManager.TotalPoints, true);   // Player won
            stateMachine.SwitchState(GameStateType.GameOver, data);
            return;
        }
        var level = LevelParser.LoadLevel(levelPath);
        blocks = BlocksPlacer.Place(level);

        if (level.Metadata.ContainsKey("Time")) {
            levelTime = int.Parse(level.Metadata["Time"]);
            timer = new LevelTimer(levelTime);
            HazardHandler.Timer = timer;
        } else {
            timer = null;
        }
    }

    public void ResumeTimer() {
        timer?.Resume();
    }

    public void PauseTimer() {
        timer?.Pause();
    }
    public void ReduceTime(int seconds) {
        if (timer != null) {
            timer.ReduceTime(seconds);
            Console.WriteLine($"[GameRunning] Time reduced by {seconds} seconds. New time: {timer.GetRemainingSeconds()}s");
        }
    }
    private void OnReduceTimeEvent(ReduceTimeEvent evt) {
        timer?.ReduceTime(evt.SecondsToReduce);
        Console.WriteLine($"[ReduceTimeEvent] Timer reduced by {evt.SecondsToReduce} seconds");
    }

    private void CheckLives() {
        if (!gameStarted)
            return;

        bool anyActiveBall = false;
        balls.Iterate(ball => {
            if (ball.IsActive) {
                anyActiveBall = true;
            }
        });

        if (!anyActiveBall && !livesHandler.IsPlayerDead()) {
            if (!livesHandler.HandleLivesLost(false)) {
                LevelManager.ResetLevels();
                var data = new GameOverData(pointsManager.TotalPoints, false);
                stateMachine.SwitchState(GameStateType.GameOver, data);
            } else {
                livesHandler.ResetLife();
                livesText.SetText($"Lives: {livesHandler.GetLives()}");

                balls.ClearContainer();
                CreateBall();
                gameStarted = false;
            }
        }
    }
    private void OnLoseLifeEvent(LoseLifeEvent evt) {
        if (livesHandler.IsPlayerDead()) {
            return;
        }
        for (int i = 0; i < evt.LivesLost; i++) {
            if (livesHandler.IsPlayerDead())
                break;
            livesHandler.LoseLife();
        }

        livesText.SetText($"Lives: {livesHandler.GetLives()}");

        if (livesHandler.IsPlayerDead()) {
            LevelManager.ResetLevels();
            var data = new GameOverData(pointsManager.TotalPoints, false); // false = lost
            stateMachine.SwitchState(GameStateType.GameOver, data);
        }
    }

    private void OnSlownessEvent(SlownessEvent evt) {
        if (evt.Player.Shape is DynamicShape shape) {
            evt.Player.ResetSpeedMultiplier();
            Console.WriteLine($"[SlownessEvent] Speed multiplier reset to normal");
        }
    }

    public void Render(WindowContext context) {
        player.RenderEntity(context);
        blocks.RenderEntities(context);
        pointsDisplay.Render(context);
        balls.RenderEntities(context);
        timerText.Render(context);
        livesText.Render(context);
        fallingEntityManager.Render(context);
    }

    public void Update() {
        player.Move();
        pointsDisplay.Update();

        PowerUpHandler.Update(016f);
        balls.Iterate(ball => {
            ball.FollowPaddle(player);
            ball.Move();
            ball.PlayerCollision(player);
            ball.BlockCollision(blocks, pointsManager);
        });

        gameEventBus.ProcessEvents();

        if (timer != null && timer.IsExpired()) {
            var data = new GameOverData(pointsManager.TotalPoints, false); // false = lost
            stateMachine.SwitchState(GameStateType.GameOver, data);

        }
        if (timer != null) {
            timerText.SetText($"Time: {timer.GetRemainingSeconds()}");
        }
        float deltaTime = 0.016f;
        timeSinceLastLifeLoss += deltaTime;

        if (timeSinceLastLifeLoss > 0.1f) {
            livesHandler.ResetLife();
            timeSinceLastLifeLoss = 0f; // reset timer after clearing justLostLife
        }

        CheckLives();
        fallingEntityManager.Update(player);

        if (BlockUtils.CountDestroyableBlocks(blocks) == 0) {
            var nextLevel = LevelManager.LoadNextLevel();
            if (nextLevel == null) {
                // No more levels so player won
                var data = new GameOverData(pointsManager.TotalPoints, true);
                stateMachine.SwitchState(GameStateType.GameOver, data);
            } else {
                LoadLevel(nextLevel);
            }
        }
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
            balls.Iterate(ball => {
                if (!ball.IsActive) {
                    ball.Launch();
                    gameStarted = true;
                }
            });
        }
        if (action == KeyboardAction.KeyPress && key == KeyboardKey.Plus) {
            stateMachine.SwitchState(GameStateType.GameOver, pointsManager.TotalPoints);
        }
        if (action == KeyboardAction.KeyPress && key == KeyboardKey.B) {
            CreateBall();
        }
        if (action == KeyboardAction.KeyPress) {
            switch (key) {
                case KeyboardKey.Num1:
                    // Test ExtraLife power-up
                    Console.WriteLine("[DEBUG] Testing ExtraLife power-up");
                    gameEventBus.RegisterEvent(new PowerUpCollectedEvent("LifePickUp"));
                    break;

                case KeyboardKey.Num2:
                    // Test PlayerSpeed power-up
                    Console.WriteLine("[DEBUG] Testing PlayerSpeed power-up");
                    gameEventBus.RegisterEvent(new PowerUpCollectedEvent("SpeedPickup"));
                    break;

                case KeyboardKey.Num3:
                    // Test DoubleSpeed power-up
                    Console.WriteLine("[DEBUG] Testing DoubleSpeed power-up");
                    gameEventBus.RegisterEvent(new PowerUpCollectedEvent("HalfSpeedPowerUp"));
                    break;

                case KeyboardKey.Num4:
                    // Test SplitBall power-up
                    Console.WriteLine("[DEBUG] Testing SplitBall power-up");
                    gameEventBus.RegisterEvent(new PowerUpCollectedEvent("SplitPowerUp"));
                    break;

                case KeyboardKey.Num5:
                    // Test InfiniteBalls power-up
                    Console.WriteLine("[DEBUG] Testing InfiniteBalls power-up");
                    gameEventBus.RegisterEvent(new PowerUpCollectedEvent("ExtraBallPowerUp"));
                    break;
            }
        }
    }
}