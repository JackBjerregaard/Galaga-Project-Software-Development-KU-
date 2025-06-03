namespace Breakout.GameComponents;

using Breakout.Entities;

/// <summary>
/// Manages the player's remaining lives in the game,
/// including gaining, losing, and checking the life status.
/// </summary>
public class Lives {
    private int lives;
    private bool justLostLife;
    private Player? player;

    /// <summary>
    /// Initializes the Lives object with a valid number of lives (minimum 1).
    /// </summary>
    /// <param name="initialValue">The initial number of lives requested.</param>
    public Lives(int initialValue) {
        lives = Math.Max(initialValue, 1);
        justLostLife = false;
    }

    /// <summary>
    /// Associates a player with this Lives tracker.
    /// </summary>
    /// <param name="player">The player instance to be tracked.</param>
    public void SetPlayer(Player player) {
        this.player = player;
    }

    /// <summary>
    /// Handles life loss when the ball is inactive.
    /// A life is only deducted if the player hasn't just lost one, controlled by an internal flag.
    /// Returns <c>false</c> if the player dies as a result of this life loss; otherwise, <c>true</c>.
    /// </summary>
    /// <param name="isBallActive">True if the ball is in play; false if it's out of bounds.</param>
    /// <returns>True if the player still has lives or no life was lost; false if the last life was lost.</returns>
    public bool HandleLivesLost(bool isBallActive) {
        if (lives <= 0) {
            return true;    // Already dead so nothing happens
        }
        if (!isBallActive && !justLostLife) {
            LoseLife();
            return lives > 0;
        }

        return true;
    }

    /// <summary>
    /// Resets the internal flag allowing a new life to be lost.
    /// </summary>
    public void ResetLifeLossFlag() {
        justLostLife = false;
    }

    /// <summary>
    /// Checks whether the player has no lives left.
    /// </summary>
    public bool IsPlayerDead() {
        return lives <= 0;
    }

    /// <summary>
    /// Decreases the player's life count by one unless they are invincible.
    /// </summary>
    public void LoseLife() {
        if (player?.IsInvincible() == true) {
            return;
        }

        lives = Math.Max(lives - 1, 0);
        justLostLife = true;
    }

    /// <summary>
    /// Increases the player's life count by one.
    /// </summary>
    public void GainLife() {
        lives++;
    }

    /// <summary>
    /// Returns the current number of lives.
    /// </summary>
    public int GetLives() {
        return lives;
    }
}