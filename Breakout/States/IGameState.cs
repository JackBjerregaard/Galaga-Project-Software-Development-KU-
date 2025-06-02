namespace Breakout.States;

using DIKUArcade.GUI;
using DIKUArcade.Input;

/// <summary>
/// Interface defining the contract for game states.
/// All game states must implement update, render, and input handling.
/// </summary>
public interface IGameState {
    void Update();
    void Render(WindowContext context);
    void HandleKeyEvent(KeyboardAction action, KeyboardKey key);
}
