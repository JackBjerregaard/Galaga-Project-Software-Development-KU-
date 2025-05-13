namespace Breakout.Events;
    public class AddPointsEvent {
        public int Points { get; private set; }

        public AddPointsEvent(int points) {
            Points = points;
        }
    }

    public class ResetPointsEvent {
    }

