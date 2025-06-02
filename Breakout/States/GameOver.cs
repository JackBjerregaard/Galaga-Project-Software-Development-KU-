namespace Breakout.States;

using System;
using System.Collections.Generic;
using System.Numerics;
using Breakout;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;

/// <summary>
/// Represents the game over screen, showing the outcome and final points.
/// Allows the player to return to the main menu or quit the game.
/// </summary>
public class GameOver : MenuStateBase {
    private readonly Text gameOver;
    private readonly Text endPoints;
    
    /// <summary>
    /// Initializes a new instance of the <see cref="GameOver"/> class.
    /// Sets up the display text and menu options based on win/loss and points.
    /// </summary>
    /// <param name="stateMachine">Reference to the game state machine.</param>
    /// <param name="points">The total points the player got.</param>
    /// <param name="won">Indicates whether the player won or lost.</param>
    public GameOver(StateMachine stateMachine, int points, bool won)
        : base(
            stateMachine,
            new List<Text> {
                new Text("Main menu", new Vector2(0.4f, 0.4f), 0.7f),
                new Text("Quit", new Vector2(0.5f, 0.3f), 0.7f)
            },
            new Image("Breakout.Assets.Images.SpaceBackground.png"),
            new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(1.0f, 1.0f))
        ) {
        gameOver = new Text(won ? "You Won!" : "Game Lost", new Vector2(0.1f, 0.7f), 0.7f);
        endPoints = new Text($"Your total points was: {points}", new Vector2(0.1f, 0.6f), 0.5f);
    }

    /// <summary>
    /// Executes the action corresponding to the currently selected menu item.
    /// Transitions to main menu or exits application.
    /// </summary>
    public override void ExecuteSelection() {
        switch (active) {
            case 0:
                stateMachine.ActiveState = new MainMenu(stateMachine);
                break;
            case 1:
                Environment.Exit(0);
                break;
        }
    }

    /// <summary>
    /// Renders the game over text and points along with the menu.
    /// </summary>
    /// <param name="context">The rendering context.</param>
    public override void Render(WindowContext context) {
        base.Render(context);
        TextUtils.CenterTextX(gameOver);
        TextUtils.CenterTextX(endPoints);
        gameOver.Render(context);
        endPoints.Render(context);
    }
}