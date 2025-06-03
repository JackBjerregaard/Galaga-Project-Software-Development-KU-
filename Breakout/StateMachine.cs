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
    public virtual void SwitchState(GameStateType stateType) {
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
    public virtual void SwitchState(GameStateType stateType, object data) {
        switch (stateType) {
            case GameStateType.GameOver:
                if (data is GameOverData gameOverData) {
                    ActiveState = new GameOver(this, gameOverData.Points, gameOverData.Won);
                }
                break;
            default:
                SwitchState(stateType);
                break;
        }
    }
}
