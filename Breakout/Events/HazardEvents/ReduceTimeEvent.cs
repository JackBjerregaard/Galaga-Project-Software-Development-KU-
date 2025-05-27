namespace Breakout.Events.HazardEvents;

public class ReduceTimeEvent {
    public int SecondsToReduce {
        get;
    }

    public ReduceTimeEvent(int secondsToReduce) {
        SecondsToReduce = secondsToReduce;
    }
}