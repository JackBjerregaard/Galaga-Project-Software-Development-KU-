namespace Breakout.PlayerRewards;

using Breakout.Blocks.Types;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class PointsManager {

    private int totalPoints = 0;
    public int TotalPoints {
        get {
            return totalPoints;
        }
    }

    public void AddPoints(int value) {
        if (value >= 0) {
            totalPoints += value;
        } else {
            throw new ArgumentException("Points value must be positive");
        }
    }

    public void Reset() {
        totalPoints = 0;
    }
}