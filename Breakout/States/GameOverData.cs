namespace Breakout.States;

/// <summary>
/// Stores the data needed for the Game Over screen.
/// </summary>
public class GameOverData {

    /// <summary>
    /// Gets the total points the player scored.
    /// </summary>
    public int Points {
        get;
    }

    /// <summary>
    /// Gets whether the player won the game.
    /// </summary>
    public bool Won {
        get;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GameOverData"/> class with points and win status.
    /// </summary>
    /// <param name="points">Player's total points.</param>
    /// <param name="won">Whether the player won.</param>
    public GameOverData(int points, bool won) {
        Points = points;
        Won = won;
    }
}