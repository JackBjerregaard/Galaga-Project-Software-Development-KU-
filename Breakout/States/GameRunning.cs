namespace Breakout.States;

using System.Numerics;
using Breakout;
using Breakout.Blocks;
using Breakout.Collisions;
using Breakout.Entities;
using Breakout.Entities.Ball;
using Breakout.Events;
using Breakout.Events.HazardEvents;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents;
using Breakout.GameComponents.PowerUps;
using Breakout.GameComponents.PowerUps.PowerUpEffect;
using Breakout.Handlers;
using Breakout.Handlers.PowerUps;
using Breakout.LevelLoader;
using Breakout.PlayerRewards;
using Breakout.Timers;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;

public class GameRunning : IGameState {
    //-----------------------------------------------------
    // Game State and Core Components
    //-----------------------------------------------------
    private GameEventBus gameEventBus;
    private StateMachine stateMachine;
    private bool gameStarted = false;
    private EventCoordinator eventCoordinator;

    //-----------------------------------------------------
    // Game Entities
    //-----------------------------------------------------
    private EntityContainer<Block> blocks = new EntityContainer<Block>();
    private Player player;
    private Dictionary<IBall, BallManager> ballManagers;
    private CollisionSystem collisionSystem;
    private EntityContainer<Ball> balls;
    private FallingEntityManager fallingEntityManager;

    //-----------------------------------------------------
    // Points and Score Management
    //-----------------------------------------------------
    private PointsManager pointsManager;
    public PointsManager points => pointsManager;
    private PointsDisplay pointsDisplay;

    //-----------------------------------------------------
    // Timer and Lives Management
    //-----------------------------------------------------
    private int levelTime;
    private LevelTimer? timer;
    private Text timerText;
    private Lives livesHandler;
    private Text livesText;


    //-----------------------------------------------------
    // Constructor and Initialization
    //-----------------------------------------------------
    public GameRunning(StateMachine stateMachine) {
        this.stateMachine = stateMachine;

        gameEventBus = BreakoutBus.GetBus();
        SubscribeToEvents();

        float playerWidth = 0.13f;
        float centerX = 0.5f - playerWidth / 2.0f;
        float bottomY = 0.1f;
        player = new Player(
            new DynamicShape(new Vector2(centerX, bottomY),
            new Vector2(0.13f, 0.02f)),
            new Image("Breakout.Assets.Images.player.png")
        );

        collisionSystem = new CollisionSystem(new List<ICollisionStrategy> {
            new BoundaryCollisionStrategy(),
            new PlayerCollisionStrategy(),
            new BlockCollisionStrategy()
        });
        ballManagers = new Dictionary<IBall, BallManager>();
        balls = new EntityContainer<Ball>();
        CreateBall();


        pointsManager = new PointsManager();
        var shape = new StationaryShape(new Vector2(0.31f, 0.935f), new Vector2(0.40f, 0.04f));
        var backgroundImage = new Image("Breakout.Assets.Images.emptyPoint.png");
        pointsDisplay = new PointsDisplay(pointsManager, backgroundImage, shape);

        fallingEntityManager = new FallingEntityManager();

        timerText = new Text($"Time: {0}", new Vector2(0.05F, 0.95F), 0.40f);
        timerText.SetColor(255, 255, 255);
        livesHandler = new Lives(3);
        livesHandler.SetPlayer(player);
        livesText = new Text($"Lives: {livesHandler.GetLives()}", new Vector2(0.80F, 0.95F), 0.40f);
        livesText.SetColor(255, 255, 255);

        var powerUpActivator = new PowerUpActivator(new PowerUpFactory());
        var livesManager = new LivesManager(livesHandler, livesText);
        var playerEffectManager = new PlayerEffectManager();

        eventCoordinator = new EventCoordinator(powerUpActivator, livesManager, playerEffectManager, gameEventBus, player, balls, timer);

        LoadLevel(LevelManager.GetCurrentLevel());

        HazardHandler.Player = player;
        if (timer != null) {
            HazardHandler.Timer = timer;
        } else {
            Console.WriteLine("[GameRunning] Warning: Timer not initialized. Hazard effects may fail.");
        }


    }

    //-----------------------------------------------------
    // Ball Management
    //-----------------------------------------------------
    private void CreateBall() {
        Ball newBall = BallFactory.CreateBall();
        balls.AddEntity(newBall);
        ballManagers[newBall] = new BallManager(newBall);
    }

    //-----------------------------------------------------
    // Level Management
    //-----------------------------------------------------
    private void LoadLevel(Level? level) {
        if (level == null) {
            CleanupStateForTransition();
            LevelManager.ResetLevels();
            var data = new GameOverData(pointsManager.TotalPoints, true);
            stateMachine.SwitchState(GameStateType.GameOver, data);
            return;
        }

        ResetLevel();

        blocks = BlocksPlacer.Place(level);

        if (level.Metadata.ContainsKey("Time")) {
            levelTime = int.Parse(level.Metadata["Time"]);
            timer = new LevelTimer(levelTime);
            HazardHandler.Timer = timer;
            eventCoordinator.UpdateTimer(timer);
        } else {
            timer = null;
            eventCoordinator.UpdateTimer(null);
        }
    }


    private void ResetLevel() {
        WidePlayerEffect.ResetEffect();
        DoubleSpeedEffect.ResetEffect();
        PlayerInvincibilityEffect.ResetEffect();

        if (player != null) {
            player.ResetSpeedMultiplier();
            player.SetInvincible(false);
            player.ResetPosition();
            player.ResetWidth();
        }

        fallingEntityManager?.Reset();
        balls?.ClearContainer();
        ballManagers.Clear();
        CreateBall();
        gameStarted = false;
        gameEventBus?.ProcessEvents();

        Console.WriteLine("[GameRunning] All power-ups, entities, and balls reset");
    }
    public void CleanupStateForTransition() {
        UnsubscribeFromEvents();
        ResetLevel();
        gameEventBus.ProcessEvents();
    }

    //-----------------------------------------------------
    // Timer Controls
    //-----------------------------------------------------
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

    //-----------------------------------------------------
    // Event Handlers
    //-----------------------------------------------------
    private void OnReduceTimeEvent(ReduceTimeEvent evt) {
        timer?.ReduceTime(evt.SecondsToReduce);
        Console.WriteLine($"[ReduceTimeEvent] Timer reduced by {evt.SecondsToReduce} seconds");
    }
    private void OnAddTimeEvent(AddTimeEvent evt) {
        if (timer != null) {
            timer.AddTime(evt.SecondsToAdd);
            Console.WriteLine($"[AddTimeEvent] Timer increased by {evt.SecondsToAdd} seconds. New time: {timer.GetRemainingSeconds()}s");
        } else {
            Console.WriteLine("[AddTimeEvent] Timer is null, cannot add time");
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
            var data = new GameOverData(pointsManager.TotalPoints, false);
            stateMachine.SwitchState(GameStateType.GameOver, data);
        }
    }

    private void OnSlownessEvent(SlownessEvent evt) {
        if (evt.Player.Shape is DynamicShape shape) {
            evt.Player.ResetSpeedMultiplier();
            Console.WriteLine($"[SlownessEvent] Speed multiplier reset to normal");
        }
    }

    private void SubscribeToEvents() {
        gameEventBus.Subscribe<LoseLifeEvent>(OnLoseLifeEvent);
        gameEventBus.Subscribe<SlownessEvent>(OnSlownessEvent);
        gameEventBus.Subscribe<ReduceTimeEvent>(OnReduceTimeEvent);
        /*         gameEventBus.Subscribe<AddTimeEvent>(OnAddTimeEvent);
         */
    }

    private void UnsubscribeFromEvents() {
        gameEventBus.Unsubscribe<LoseLifeEvent>(OnLoseLifeEvent);
        gameEventBus.Unsubscribe<SlownessEvent>(OnSlownessEvent);
        gameEventBus.Unsubscribe<ReduceTimeEvent>(OnReduceTimeEvent);
        /*        gameEventBus.Unsubscribe<AddTimeEvent>(OnAddTimeEvent);
        */
        eventCoordinator?.UnsubscribeFromEvents();
    }
    //-----------------------------------------------------
    // Life Management
    //-----------------------------------------------------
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
                CleanupStateForTransition();
                LevelManager.ResetLevels();
                var data = new GameOverData(pointsManager.TotalPoints, false);
                stateMachine.SwitchState(GameStateType.GameOver, data);
            } else {
                livesHandler.ResetLifeLossFlag();
                livesText.SetText($"Lives: {livesHandler.GetLives()}");

                balls.ClearContainer();
                CreateBall();
                gameStarted = false;
            }
        }
    }

    //-----------------------------------------------------
    // Game Rendering
    //-----------------------------------------------------
    public void Render(WindowContext context) {
        player.RenderEntity(context);
        blocks.RenderEntities(context);
        pointsDisplay.Render(context);
        balls.RenderEntities(context);
        timerText.Render(context);
        livesText.Render(context);
        fallingEntityManager.Render(context);
    }

    //-----------------------------------------------------
    // Game Logic Update
    //-----------------------------------------------------
    public void Update() {
        player.Move();
        pointsDisplay.Update();
        balls.Iterate(ball => {
            if (ballManagers.ContainsKey(ball)) {
                ballManagers[ball].FollowPaddle(player);
                ball.Move();

                collisionSystem.HandleCollision(ball, player);
                collisionSystem.HandleCollision(ball, blocks, pointsManager);
                collisionSystem.HandleCollision(ball, null);

            }
        });

        gameEventBus.ProcessEvents();


        if (timer != null && timer.IsExpired()) {
            CleanupStateForTransition();
            var data = new GameOverData(pointsManager.TotalPoints, false);
            stateMachine.SwitchState(GameStateType.GameOver, data);
        }
        if (timer != null) {
            timerText.SetText($"Time: {timer.GetRemainingSeconds()}");
        }

        CheckLives();
        fallingEntityManager.Update(player);
        if (BlockCounter.CountDestroyableBlocks(blocks) == 0) {
            var nextLevel = LevelManager.LoadNextLevel();
            if (nextLevel == null) {
                var data = new GameOverData(pointsManager.TotalPoints, true);
                stateMachine.SwitchState(GameStateType.GameOver, data);
            } else {
                LoadLevel(nextLevel);
            }
        }
    }

    //-----------------------------------------------------
    // Input Handling
    //-----------------------------------------------------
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
                if (!ball.IsActive && ballManagers.ContainsKey(ball)) {
                    ballManagers[ball].LaunchRandomly();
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
                    Console.WriteLine("[DEBUG] Testing ExtraLife power-up");
                    gameEventBus.RegisterEvent(new PowerUpCollectedEvent("ExtraLife"));
                    break;
                case KeyboardKey.Num2:
                    Console.WriteLine("[DEBUG] Testing MoreTime Power up");
                    gameEventBus.RegisterEvent(new PowerUpCollectedEvent("IncreaseTime"));
                    break;
                case KeyboardKey.Num3:
                    Console.WriteLine("[DEBUG] Testing DoubleSpeed power-up");
                    gameEventBus.RegisterEvent(new PowerUpCollectedEvent("SpeedPowerUp"));
                    break;
                case KeyboardKey.Num4:
                    Console.WriteLine("[DEBUG] Testing invincibilty");
                    gameEventBus.RegisterEvent(new PowerUpCollectedEvent("Invincible"));
                    break;
                case KeyboardKey.Num5:
                    Console.WriteLine("[DEBUG] testing wide player ");
                    gameEventBus.RegisterEvent(new PowerUpCollectedEvent("WidePowerUp"));
                    break;
                case KeyboardKey.Num6:
                    Console.WriteLine("[DEBUG] Testing Slowness hazard");
                    gameEventBus.RegisterEvent(new HazardCollectedEvent("Slowness"));
                    break;
                case KeyboardKey.Num7:
                    Console.WriteLine("[DEBUG] Testing ReduceTime hazard");
                    gameEventBus.RegisterEvent(new HazardCollectedEvent("ReduceTime"));
                    break;
                case KeyboardKey.Num8:
                    Console.WriteLine("[DEBUG] Testing LoseLife hazard");
                    gameEventBus.RegisterEvent(new HazardCollectedEvent("LoseLife"));
                    break;
            }
        }
    }
}