namespace Breakout.States;

using System;
using System.Collections.Generic;
using System.Numerics;
using Breakout.LevelLoader;
using Breakout.Utilities;
using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;

public class MainMenu : IGameState {
    private Text newGame;
    private Text quit;
    private int active = 0;
    private Image backGroundImage;
    private StationaryShape backGroundShape;
    private StateMachine stateMachine;

    public MainMenu(StateMachine stateMachine) {
        this.stateMachine = stateMachine;
        backGroundImage = new Image("Breakout.Assets.Images.BreakoutTitleScreen.png");

        backGroundShape = new StationaryShape(
            new Vector2(0.0f, 0.0f),
            new Vector2(1.0f, 1f)
        );
        newGame = new Text("New Game", new Vector2(0.3f, 0.5f), 0.7f);
        quit = new Text("Quit", new Vector2(0.4f, 0.4f), 0.7f);

    }


    public void Update() {
    }

    public void Render(WindowContext context) {
        backGroundImage.Render(context, backGroundShape);


        RenderMenuButton(newGame, 0, context);
        RenderMenuButton(quit, 1, context);

    }
    private void RenderMenuButton(Text button, int index, WindowContext context) {
        if (index == active) {
            button.SetColor(255, 0, 0);
        } else {
            button.SetColor(255, 255, 255);
        }
        TextUtils.RenderCenteredX(button, context);
        button.Render(context);
    }

    public void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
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
                        BreakoutBus.ResetBus();
                        LevelManager.ResetLevels();
                        stateMachine.ActiveState = new GameRunning(stateMachine);
                    } else if (active == 1) {
                        Environment.Exit(0);
                    }
                    break;
            }
        }
    }

}
