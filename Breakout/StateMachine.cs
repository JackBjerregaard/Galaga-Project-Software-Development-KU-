namespace Breakout;

using Breakout.States;

public class StateMachine {
    public IGameState PreviousState { get; private set; }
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
        activeState = new GameRunning(this);
        PreviousState = activeState;
    }
}
