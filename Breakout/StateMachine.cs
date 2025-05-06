namespace Breakout;

using Breakout.States;

public enum GameStateType {
    MainMenu,
    GameRunning,
    GamePaused
}

public class StateMachine {
    public IGameState PreviousState {
        get; private set;
    }
    private IGameState activeState;
    public IGameState ActiveState {
        get => activeState;
        set {
            PreviousState = activeState;
            activeState = value;
        }
    }

    public StateMachine() {
        // Initialize with MainMenu as the first state
        activeState = new MainMenu(this);
        PreviousState = activeState;
    }
    public void SwitchState(GameStateType stateType) {
        switch (stateType) {
            case GameStateType.MainMenu:
                ActiveState = new MainMenu(this);
                break;
            case GameStateType.GameRunning:
                ActiveState = new GameRunning(this);
                break;
            case GameStateType.GamePaused:
                ActiveState = new GamePaused(this);
                break;
        }
    }
}
