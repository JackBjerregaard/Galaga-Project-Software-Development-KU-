namespace Breakout.States;

using System;
using System.Collections.Generic;
using System.Numerics;
using Breakout.LevelLoader;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

/// <summary>
/// Represents the main menu state where the player can start a new game or quit.
/// </summary>
public class MainMenu : MenuStateBase {

     /// <summary>
    /// Initializes a new instance of the <see cref="MainMenu"/> class.
    /// </summary>
    /// <param name="stateMachine">Reference to the game state machine.</param>
    public MainMenu(StateMachine stateMachine)
        : base(
            stateMachine,
            new List<Text> {
                new Text("New Game", new Vector2(0.3f, 0.5f), 0.7f),
                new Text("Quit", new Vector2(0.4f, 0.4f), 0.7f)
            },
            new Image("Breakout.Assets.Images.BreakoutTitleScreen.png"),
            new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(1.0f, 1.0f))
        ) {
    }
    /// <summary>
    /// Executes the action for the selected main menu item.
    /// Starts a new game or exits the application.
    /// </summary>
    public override void ExecuteSelection() {
        switch (active) {
            case 0:
                BreakoutBus.ResetBus();
                LevelManager.ResetLevels();
                stateMachine.ActiveState = new GameRunning(stateMachine);
                break;
            case 1:
                Environment.Exit(0);
                break;
        }
    }
}