namespace Breakout;

using Breakout.States;

public enum GameStateType {
    MainMenu,
    GameRunning,
    GamePaused,
    GameOver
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
    public void SwitchState(GameStateType stateType, int points) {
        switch (stateType) {
            case GameStateType.GameOver:
                ActiveState = new GameOver(this, points);
                break;
            default:
                SwitchState(stateType);
                break;
        }
    }
}
