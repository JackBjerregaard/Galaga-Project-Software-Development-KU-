namespace Breakout.Events;
/// <summary>
/// Represents an event that add points
/// </summary>
public class AddPointsEvent {
    /// <summary>
    /// Gets the number of points to add.
    /// </summary>
    public int Points {
        get; private set;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="AddPointsEvent"/> class with the specified points.
    /// </summary>
    /// <param name="points">The number of points to add.</param>
    public AddPointsEvent(int points) {
        Points = points;
    }
}

