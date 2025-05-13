namespace Breakout.PlayerRewards;

using Breakout.Blocks.Types;
using Breakout.Events;
using DIKUArcade.Events;
using DIKUArcade.Entities;

public class PointsManager {
    private int totalPoints;
    public int TotalPoints {
        get {
            return totalPoints;
        }
    }
    public PointsManager(){
        // Subscribing to specific event
        BreakoutBus.GetBus().Subscribe<AddPointsEvent>(HandleAddPoints);
        BreakoutBus.GetBus().Subscribe<ResetPointsEvent>(HandleResetPoints);
        totalPoints = 0;
    }

    // Method to unsubscribe from events
    public void Unsubscribe() {
        BreakoutBus.GetBus().Unsubscribe<AddPointsEvent>(HandleAddPoints);
        BreakoutBus.GetBus().Unsubscribe<ResetPointsEvent>(HandleResetPoints);
    }

    private void HandleAddPoints(AddPointsEvent pointsEvent){
        try {
            AddPoints(pointsEvent.Points);
        } catch (ArgumentException ex) {
        // Throw as InvalidOperationException to avoid TargetInvocationException from DIKUArcade.Events
            throw new InvalidOperationException("Failed to add points", ex);
        }
    }
    

    private void AddPoints(int points){
        if (points < 0){
            throw new ArgumentException("Points cannot be negative.");
        }
        totalPoints += points;
    }

    private void HandleResetPoints(ResetPointsEvent _){
        totalPoints = 0;
    }
}
    
/*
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
*/
