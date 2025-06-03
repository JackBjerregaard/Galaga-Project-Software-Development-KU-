namespace Breakout.States;

using System.Collections.Generic;
using Breakout;
using Breakout.Utilities;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;

/// <summary>
/// Abstract base class for menu states with menu logic.
/// Handles menu rendering, navigation, and selection execution.
/// </summary>
public abstract class MenuStateBase : IGameState {
    protected List<Text> menuItems;
    protected int active;
    protected StateMachine stateMachine;
    protected Image background;
    protected StationaryShape backgroundShape;

    /// <summary>
    /// Initializes a new instance of the <see cref="MenuStateBase"/> class.
    /// </summary>
    /// <param name="stateMachine">The state machine controlling game states.</param>
    /// <param name="menuItems">List of menu item texts.</param>
    /// <param name="background">Background image for the menu.</param>
    /// <param name="backgroundShape">Shape and size of the background.</param>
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

    /// <summary>
    /// Executes the selected menu action.
    /// </summary>
    public abstract void ExecuteSelection();

    /// <summary>
    /// Updates the menu state logic.
    /// </summary>
    public virtual void Update() {
    }

    /// <summary>
    /// Renders the menu background and menu items.
    /// Highlights the active selection.
    /// </summary>
    /// <param name="context">The rendering context.</param>
    public virtual void Render(WindowContext context) {
        background.Render(context, backgroundShape);
        for (int i = 0; i < menuItems.Count; i++) {
            bool isActive = i == active;

            // Red if active, white otherwise
            byte r = 255;
            byte g = (byte) (isActive ? 0 : 255);
            byte b = (byte) (isActive ? 0 : 255);

            menuItems[i].SetColor(r, g, b);
            TextUtils.CenterTextX(menuItems[i]);
            menuItems[i].Render(context);
        }
    }
    /// <summary>
    /// Handles keyboard input for menu navigation and selection.
    /// </summary>
    /// <param name="action">Keyboard action (press/release).</param>
    /// <param name="key">The key pressed.</param>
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