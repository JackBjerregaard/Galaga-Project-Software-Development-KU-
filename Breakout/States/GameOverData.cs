namespace Breakout.States;

public class GameOverData {
    public int Points {
        get;
    }
    public bool Won {
        get;
    }

    public GameOverData(int points, bool won) {
        Points = points;
        Won = won;
    }
}