namespace Breakout.States;

using System;
using System.Collections.Generic;
using System.Numerics;
using Breakout.LevelLoader;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class MainMenu : MenuStateBase {
    public MainMenu(StateMachine stateMachine)
        : base(
            stateMachine,
            new List<Text> {
                new Text("New Game", new Vector2(0.3f, 0.5f), 0.7f),
                new Text("Quit", new Vector2(0.4f, 0.4f), 0.7f)
            },
            new Image("Breakout.Assets.Images.BreakoutTitleScreen.png"),
            new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(1.0f, 1.0f))
        ) { }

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