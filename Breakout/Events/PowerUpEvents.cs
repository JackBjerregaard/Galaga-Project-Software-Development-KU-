namespace Breakout.Events;

using System.Numerics;
using DIKUArcade;

public class PowerUpSpawnEvent {
    public float X { get; }
    public float Y { get; }
    public string Type { get; }

    public PowerUpSpawnEvent(Vector2 position, string type) {
        X = position.X;
        Y = position.Y;
        Type = type;
    }
}

public class PowerUpCollectedEvent {
    public string Type { get; }

    public PowerUpCollectedEvent(string type) {
        Type = type;
    }
}
