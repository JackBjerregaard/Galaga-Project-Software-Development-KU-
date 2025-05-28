using DIKUArcade.Entities;
using Breakout.Entities.Ball;

public interface ICollisionStrategy {
    bool CanHandle(Ball ball, object? other);
    void Handle(Ball ball, object? other, object? context = null);
}