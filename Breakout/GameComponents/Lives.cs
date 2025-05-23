namespace Breakout.GameComponents;

using Breakout.Entities;

public class Lives {

    private int lives;
    private bool justLostLife;
    private Player? player;

    public Lives(int value) {
        this.lives = InitialLives(value);
        this.justLostLife = false;
    }

    private int InitialLives(int value) {
        if (value > 0) {
            return value;
        } else {
            return 1;
        }
    }

    public void SetPlayer(Player player) {
        this.player = player;
    }

    public bool HandleLivesLost(bool isBallActive) {
        if (!isBallActive && !justLostLife) {
            if (lives > 1) {
                LoseLife();
                justLostLife = true;
                return true;
            } else if (lives == 1) {
                LoseLife();
                justLostLife = true;
                return false;
            }
        }
        return true;
    }

    public void ResetLife() {
        justLostLife = false;
    }

    public bool IsPlayerDead() {
        if (lives <= 0) {
            return true;
        } else {
            return false;
        }
    }
    public void LoseLife() {
        if (player != null && player.IsInvincible()) {
            Console.WriteLine("[Lives] LoseLife - Player is invincible, skipping life loss");
            return;
        }

        if (justLostLife)
            return;

        lives -= 1;
        if (lives < 0) {
            lives = 0;
        }
        justLostLife = true;
    }
    public void GainLife() {
        lives++;
    }

    public int GetLives() {
        return lives;
    }
}