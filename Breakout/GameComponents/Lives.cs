namespace Breakout.GameComponents;

public class Lives {

    private int lives;
    private bool justLostLife;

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
        if (justLostLife)
            return;

        lives -= 1;
        if (lives < 0) {
            lives = 0;
        }
        justLostLife = true;
    }
    public void GainLife() {
    lives ++;
    }

    public int GetLives() {
        return lives;
    }
}