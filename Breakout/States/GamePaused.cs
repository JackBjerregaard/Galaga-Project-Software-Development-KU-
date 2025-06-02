namespace Breakout.States;

using System.Collections.Generic;
using System.Numerics;
using Breakout;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Input;

/// <summary>
/// Represents the pause menu state, allowing the player to resume or quit to main menu.
/// </summary>
public class GamePaused : MenuStateBase {

    /// <summary>
    /// Initializes a new instance of the <see cref="GamePaused"/> class with the given state machine.
    /// </summary>
    /// <param name="stateMachine">Reference to the game state machine.</param>
    public GamePaused(StateMachine stateMachine)
        : base(
            stateMachine,
            new List<Text> {
                new Text("Continue", new Vector2(0.3f, 0.6f), 0.7f),
                new Text("Main menu", new Vector2(0.3f, 0.5f), 0.7f)
            },
            new Image("Breakout.Assets.Images.SpaceBackground.png"),
            new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(1.0f, 1.0f))
        ) {
    }

    /// <summary>
    /// Executes the action of the currently selected pause menu item.
    /// Continues the game or returns to main menu.
    /// </summary>
    public override void ExecuteSelection() {
        switch (active) {
            case 0:
                if (stateMachine.PreviousState is GameRunning running) {
                    running.ResumeTimer();
                }
                stateMachine.ActiveState = stateMachine.PreviousState;
                break;
            case 1:
                stateMachine.ActiveState = new MainMenu(stateMachine);
                break;
        }
    }

    /// <summary>
    /// Handles keyboard events for Pause Menu navigation and unpausing.
    /// </summary>
    /// <param name="action">The keyboard action (press, release).</param>
    /// <param name="key">The keyboard key pressed.</param>
    public override void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        if (action == KeyboardAction.KeyPress && key == KeyboardKey.Escape) {
            stateMachine.ActiveState = stateMachine.PreviousState;
            return;
        }

        base.HandleKeyEvent(action, key);
    }
}