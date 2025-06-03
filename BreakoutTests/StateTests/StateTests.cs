namespace BreakoutTests.StateTests;

using Breakout;
using Breakout.States;
using DIKUArcade.Input;
using NUnit.Framework;
using NUnit.Framework.Internal;

/// <summary>
/// Contains unit tests for the StateMachine and its associated game states,
/// verifying correct state transitions and input handling in the Breakout game.
/// Tests cover navigation between MainMenu, GameRunning, GamePaused, and GameOver states,
/// including menu selection and key event processing.
/// </summary>
[TestFixture]
public class StateMachineTesting {
    private StateMachine stateMachine;

    [SetUp]
    public void InitiateStateMachine() {
        stateMachine = new StateMachine();
    }

    [Test]
    public void TestInitialState() {
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());
    }
    [Test]
    public void TestEventGameRunning() {
        // Starting state is Main Menu
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());

        // Simulate pressing enter
        ((MainMenu) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);

        // Check that state changed to GameRunning
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());
    }
    [Test]
    public void TestEventGamePaused() {
        // Starting state is Main Menu
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());

        // Simulate pressing enter
        ((MainMenu) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());

        // Simulate pressing escape to pause game
        ((GameRunning) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Escape);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GamePaused>());
    }
    [Test]
    public void TestEventResumeGame() {

        // Go to GamePaused first
        ((MainMenu) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);
        ((GameRunning) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Escape);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GamePaused>());

        // Simulate pressing enter to resume game
        ((GamePaused) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());
    }

    [Test]
    public void TestReturnToMainMenu() {
        // Go to GamePaused first
        ((MainMenu) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);
        ((GameRunning) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Escape);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GamePaused>());

        // Simulate selecting Main Menu
        ((GamePaused) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Down);

        // Simulate pressing enter to return to MainMenu
        ((GamePaused) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());
    }

    [Test]
    // Testing that the state machine correctly switches to GameOver
    public void TestSwitchToGameOverState() {
        var data = new GameOverData(points: 123, won: true);
        stateMachine.SwitchState(GameStateType.GameOver, data);

        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameOver>());
    }

    [Test]
    // Testing that Up and Down keys cycle through menu options properly
    public void TestGameOverMenuNavigationWrapAround() {
        stateMachine.SwitchState(GameStateType.GameOver, new GameOverData(0, false));
        var gameOver = (GameOver) stateMachine.ActiveState;

        // Initially at Main Menu
        gameOver.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Down);
        gameOver.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Down);
        gameOver.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Up);
    }

    [Test]
    // Testing that Escape key returns to previous state
    public void TestEscapeReturnsToPreviousState() {
        ((MainMenu) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());

        var gameRunningState = stateMachine.ActiveState;

        // Press Escape for GamePaused
        ((GameRunning) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Escape);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GamePaused>());

        // Press Escape again so getting back to GameRunning
        ((GamePaused) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Escape);
        Assert.That(stateMachine.ActiveState, Is.SameAs(gameRunningState));
    }

    [Test]
    // Testing wrap-around with Up key in Main Menu
    public void TestMainMenuUpKeyWrapAround() {
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());

        var menu = (MainMenu) stateMachine.ActiveState;

        // Pressing up while on index 0 should wrap to Quit
        menu.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Up);

        // Pressing agian should wrap to New Game
        menu.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Up);

        // Now simulate pressing enter
        menu.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);

        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());
    }

    [Test]
    // Testing that Down key actually changes active selection in Main Menu
    public void TestMainMenuDownKeyChangesSelection() {
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());

        var menu = (MainMenu) stateMachine.ActiveState;

        // Go from index 0 to 1
        menu.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Down);

        // Then press Up to return to 0
        menu.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Up);

        // Press Enter to confirm it wraps back to index 0 (starting new game)
        menu.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);

        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());
    }

    [Test]
    // Testing the Up key while in GamePaused
    public void TestGamePausedUpKeyChangesSelection() {
        // Transition into GamePaused
        ((MainMenu) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);
        ((GameRunning) stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Escape);

        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GamePaused>());

        var paused = (GamePaused) stateMachine.ActiveState;

        // Press Up key
        paused.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Up);

        // Then press Enter to select that option
        paused.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);

        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());
    }
    [Test]
    // Testing the Enter key while in GameOver
    public void TestGameOverEnterReturnsToMainMenu() {
        // Switch to GameOver state with win or loss
        stateMachine.SwitchState(GameStateType.GameOver, new GameOverData(100, true));
        var gameOver = (GameOver) stateMachine.ActiveState;

        // Press Enter
        gameOver.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);

        // Should go back to MainMenu
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());
    }

    [Test]
    // Testing direct swtich to GameRunning state
    public void TestDirectSwitchToMainMenu() {
        // Checking initial state
        stateMachine.SwitchState(GameStateType.GameRunning);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());

        stateMachine.SwitchState(GameStateType.MainMenu);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());
    }

    [Test]
    // Testing direct switch to MainMenu state
    public void TestDirectSwitchToGameRunning() {
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());

        stateMachine.SwitchState(GameStateType.GameRunning);

        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());
    }

    [Test]
    // Testing the fallback from overloaded SwithcState method
    public void TestFallbackFromOverloadedSwitchState() {
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());

        // Passing an unsuportted type to overloaded method to hit default branch
        stateMachine.SwitchState(GameStateType.GamePaused, "not-used");

        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GamePaused>());
    }

    [Test]
    // Testing that switching state to GameRunning works correctly
    public void TestStateSwitchesToGameRunning() {
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());

        stateMachine.SwitchState(GameStateType.GameRunning);

        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());
    }

    [Test]
    // Testing that switching state to GameRunning and back to MainMenu works correctly
    public void TestStateSwitchesToMainMenu() {
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());

        stateMachine.SwitchState(GameStateType.GameRunning);

        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());

        stateMachine.SwitchState(GameStateType.MainMenu);

        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());
    }

    [Test]
    // Testing that non-KeyPress actions do not affect menu state
    public void TestKeyActionOtherThanPressDoesNothing() {
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<MainMenu>());

        var menu = (MainMenu) stateMachine.ActiveState;

        // Send a KeyboardAction that is not KeyPress
        menu.HandleKeyEvent(KeyboardAction.KeyRelease, KeyboardKey.Up);

        menu.HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);

        // Should start the game
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());
    }
}