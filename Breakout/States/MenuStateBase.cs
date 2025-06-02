namespace Breakout.States;

using System.Collections.Generic;
using Breakout;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;

public abstract class MenuStateBase : IGameState {
    protected List<Text> menuItems;
    protected int active;
    protected StateMachine stateMachine;
    protected Image background;
    protected StationaryShape backgroundShape;
    protected MenuStateBase(
        StateMachine stateMachine,
        List<Text> menuItems,
        Image background,
        StationaryShape backgroundShape
    ) {
        this.stateMachine = stateMachine;
        this.menuItems = menuItems;
        this.background = background;
        this.backgroundShape = backgroundShape;
        this.active = 0;
    }

    public abstract void ExecuteSelection();

    public virtual void Update() {
    }

    public virtual void Render(WindowContext context) {
    background.Render(context, backgroundShape);
    for (int i = 0; i < menuItems.Count; i++) {
        bool isActive = i == active;

        // Red if active, white otherwise
        byte r = 255;
        byte g = (byte)(isActive ? 0 : 255);
        byte b = (byte)(isActive ? 0 : 255);

        menuItems[i].SetColor(r, g, b);
        TextUtils.CenterTextX(menuItems[i]);
        menuItems[i].Render(context);
    }
}

    public virtual void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        if (action != KeyboardAction.KeyPress)
            return;

        switch (key) {
            case KeyboardKey.Up:
                active = (active - 1 + menuItems.Count) % menuItems.Count;
                break;
            case KeyboardKey.Down:
                active = (active + 1) % menuItems.Count;
                break;
            case KeyboardKey.Enter:
                ExecuteSelection();
                break;
        }
    }
}