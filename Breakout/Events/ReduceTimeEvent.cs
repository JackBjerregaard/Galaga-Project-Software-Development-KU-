namespace Breakout.Events;

public class ReduceTimeEvent {
    public int SecondsToReduce {
        get;
    }

    public ReduceTimeEvent(int secondsToReduce) {
        SecondsToReduce = secondsToReduce;
    }
}