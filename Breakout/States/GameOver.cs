namespace Breakout.States;

using System;
using System.Collections.Generic;
using System.Numerics;
using Breakout;
using Breakout.PlayerRewards;
using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using Breakout.Utilities;

public class GameOver : IGameState {
    private Text gameOver;
    private Text endPoints;
    private Text mainMenu;
    private Text quit;
    private StateMachine stateMachine;
    private Image backGroundImage;
    private Shape backGroundShape;
    private int active = 0;

    public GameOver(StateMachine stateMachine, int points, bool won) {
        this.stateMachine = stateMachine;

         if (won) {
            gameOver = new Text("You Won!", new Vector2(0.1f, 0.7f), 0.7f);
        } else {
            gameOver = new Text("Game Lost", new Vector2(0.1f, 0.7f), 0.7f);
        }

        endPoints = new Text($"Your total points was: {points}", new Vector2(0.1f, 0.6f), 0.5f);

        mainMenu = new Text("Main menu", new Vector2(0.4f, 0.4f), 0.7f);

        quit = new Text("Quit", new Vector2(0.5f, 0.3f), 0.7f);

        backGroundImage = new Image("Breakout.Assets.Images.SpaceBackground.png");
        backGroundShape = new StationaryShape(
            new Vector2(0.0f, 0.0f),
            new Vector2(1.0f, 1f)
        );
    }

    public void Update() {
    }

    public void Render(WindowContext context) {
        backGroundImage.Render(context, backGroundShape);

        TextUtils.CenterTextX(gameOver);
        TextUtils.CenterTextX(endPoints);
        TextUtils.CenterTextX(mainMenu);
        TextUtils.CenterTextX(quit);

        gameOver.Render(context);
        endPoints.Render(context);

        RenderMenuButton(mainMenu, 0, context);
        RenderMenuButton(quit, 1, context);
    }




    private void RenderMenuButton(Text button, int index, WindowContext context) {
        if (index == active) {
            button.SetColor(255, 0, 0); // Red
        } else {
            button.SetColor(255, 255, 255); // White
        }
        button.Render(context);
    }

    public void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        if (action == KeyboardAction.KeyPress && key == KeyboardKey.Escape) {
            stateMachine.ActiveState = stateMachine.PreviousState;
        }

        const int MAX_INDEX = 2;

        if (action == KeyboardAction.KeyPress) {
            switch (key) {
                case KeyboardKey.Up:
                    active = (active - 1 + MAX_INDEX) % MAX_INDEX;
                    break;

                case KeyboardKey.Down:
                    active = (active + 1) % MAX_INDEX;
                    break;

                case KeyboardKey.Enter:
                    if (active == 0) {
                        stateMachine.ActiveState = new MainMenu(stateMachine);
                    } else if (active == 1){
                        Environment.Exit(0);
                    }
                    break;
            }
        }
    }
}