namespace Breakout.Entities.Ball;
using System.Numerics;
using DIKUArcade.Entities;


public interface IBall {
    bool IsActive {
        get;
    }
    float Speed {
        get;
    }
    Shape Shape {
        get;
    }

    void Activate();
    void Deactivate();
    void Move();
    void Reset();
    void ChangeDirection(Vector2 direction);
    void ChangeSpeed(float speed);
    void AdjustPosition(Vector2 newposition);
}