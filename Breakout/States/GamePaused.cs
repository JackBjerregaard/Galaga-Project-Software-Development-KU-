namespace Breakout.States;

using System.Collections.Generic;
using System.Numerics;
using Breakout;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Input;

public class GamePaused : MenuStateBase {
    public GamePaused(StateMachine stateMachine)
        : base(
            stateMachine,
            new List<Text> {
                new Text("Continue", new Vector2(0.3f, 0.6f), 0.7f),
                new Text("Main menu", new Vector2(0.3f, 0.5f), 0.7f)
            },
            new Image("Breakout.Assets.Images.SpaceBackground.png"),
            new StationaryShape(new Vector2(0.0f, 0.0f), new Vector2(1.0f, 1.0f))
        ) { }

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

    public override void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        if (action == KeyboardAction.KeyPress && key == KeyboardKey.Escape) {
            stateMachine.ActiveState = stateMachine.PreviousState;
            return;
        }

        base.HandleKeyEvent(action, key);
    }
}