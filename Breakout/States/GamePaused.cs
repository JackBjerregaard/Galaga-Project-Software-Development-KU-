namespace Breakout.States;

using System;
using System.Collections.Generic;
using System.Numerics;
using Breakout;
using Breakout.Utilities;
using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;


public class GamePaused : IGameState {
    private Text continueGame;
    private Text mainMenu;
    private StateMachine stateMachine;
    private Image backGroundImage;
    private StationaryShape backGroundShape;
    private int active = 0;

    public GamePaused(StateMachine stateMachine) {
        this.stateMachine = stateMachine;
        continueGame = new Text("Continue", new Vector2(0.3f, 0.6f), 0.7f);
        mainMenu = new Text("Main menu", new Vector2(0.3f, 0.5f), 0.7f);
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

        RenderMenuButton(continueGame, 0, context);
        RenderMenuButton(mainMenu, 1, context);
    }

    private void RenderMenuButton(Text button, int index, WindowContext context) {
        if (index == active) {
            button.SetColor(255, 0, 0); // Red
        } else {
            button.SetColor(255, 255, 255); // White
        }
        /* TextUtils.CenterTextX(button); */
        /* button.Render(context); */
        TextUtils.RenderCenteredX(button, context);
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
                        if (stateMachine.PreviousState is GameRunning running) {
                            running.ResumeTimer();
                        }
                        stateMachine.ActiveState = stateMachine.PreviousState;
                    } else if (active == 1) {
                        stateMachine.ActiveState = new MainMenu(stateMachine);
                    }
                    break;
            }
        }
    }
}