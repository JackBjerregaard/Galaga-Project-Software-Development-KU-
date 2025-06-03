namespace Breakout.Events.HazardEvents;

/// <summary>
/// Event indicating a reduction in the level timer.
/// </summary>
public class ReduceTimeEvent {
    /// <summary>
    /// The number of seconds to subtract from the timer.
    /// </summary>
    public int SecondsToReduce {
        get;
    }

    public ReduceTimeEvent(int secondsToReduce) {
        SecondsToReduce = secondsToReduce;
    }
}