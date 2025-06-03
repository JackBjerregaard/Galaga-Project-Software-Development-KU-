namespace Breakout.PlayerRewards;

using Breakout.Blocks.Types;
using Breakout.Events;
using DIKUArcade.Entities;
using DIKUArcade.Events;
/// <summary>
/// Manages the player's accumulated points by listening to events 
/// such as adding points and resetting points.
/// </summary>  
public class PointsManager {
    private int totalPoints;
    /// <summary>
    /// Gets the current total points accumulated by the player.
    /// </summary>
    public int TotalPoints {
        get; private set;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PointsManager"/> class 
    /// and subscribes to relevant events.
    /// </summary>
    public PointsManager() {
        BreakoutBus.GetBus().Subscribe<AddPointsEvent>(HandleAddPoints);
        BreakoutBus.GetBus().Subscribe<ResetPointsEvent>(HandleResetPoints);
        totalPoints = 0;
    }

    /// <summary>
    /// Unsubscribes from all events to clean up resources.
    /// </summary>
    public void Unsubscribe() {
        BreakoutBus.GetBus().Unsubscribe<AddPointsEvent>(HandleAddPoints);
        BreakoutBus.GetBus().Unsubscribe<ResetPointsEvent>(HandleResetPoints);
    }
    /// <summary>
    /// Event handler for adding points.
    /// Adds points from the received event.
    /// Throws InvalidOperationException if points are invalid.
    /// </summary>
    /// <param name="pointsEvent">The event carrying the points to add.</param>
    private void HandleAddPoints(AddPointsEvent pointsEvent) {
        try {
            AddPoints(pointsEvent.Points);
        } catch (ArgumentException ex) {
            // Throw as InvalidOperationException to avoid TargetInvocationException from DIKUArcade.Events
            throw new InvalidOperationException("Failed to add points", ex);
        }
    }

    /// <summary>
    /// Adds the specified number of points to the total.
    /// Throws ArgumentException if points is negative.
    /// </summary>
    /// <param name="points">The number of points to add.</param>
    private void AddPoints(int points) {
        if (points < 0) {
            throw new ArgumentException("Points cannot be negative.");
        }
        TotalPoints += points;
    }

    /// <summary>
    /// Event handler for resetting points.
    /// Resets total points to zero.
    /// </summary>
    /// <param name="_">Unused event parameter.</param>
    private void HandleResetPoints(ResetPointsEvent _) {
        TotalPoints = 0;
    }
}

