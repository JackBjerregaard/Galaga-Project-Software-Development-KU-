namespace BreakoutTests.StateTests;

using System.Numerics;
using Breakout;
using Breakout.Blocks;
using Breakout.Entities;
using Breakout.States;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using NUnit.Framework;
using NUnit.Framework.Internal;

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
        ((MainMenu)stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Enter);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GameRunning>());

        var gameRunningState = stateMachine.ActiveState;

        // Press Escape for GamePaused
        ((GameRunning)stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Escape);
        Assert.That(stateMachine.ActiveState, Is.InstanceOf<GamePaused>());

        // Press Escape again so getting back to GameRunning
        ((GamePaused)stateMachine.ActiveState).HandleKeyEvent(KeyboardAction.KeyPress, KeyboardKey.Escape);
        Assert.That(stateMachine.ActiveState, Is.SameAs(gameRunningState));
}
}