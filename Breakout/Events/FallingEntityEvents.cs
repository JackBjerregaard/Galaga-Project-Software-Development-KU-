namespace Breakout.Events;

using System.Numerics;

public class PowerUpSpawnEvent {
    public float X, Y;
    public string Type;
    public PowerUpSpawnEvent(Vector2 pos, string type) {
        X = pos.X;
        Y = pos.Y;
        Type = type;
    }
}

public class HazardSpawnEvent {
    public float X, Y;
    public string Type;
    public HazardSpawnEvent(Vector2 pos, string type) {
        X = pos.X;
        Y = pos.Y;
        Type = type;
    }
}

public class PowerUpCollectedEvent {
    public string Type;
    public PowerUpCollectedEvent(string type) {
        Type = type;
    }
}

public class HazardCollectedEvent {
    public string Type;
    public HazardCollectedEvent(string type) {
        Type = type;
    }
}