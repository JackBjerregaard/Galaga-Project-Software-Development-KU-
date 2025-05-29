using DIKUArcade.Entities;
using Breakout.Entities.Ball;

public interface ICollisionStrategy {
    bool CanHandle(IBall ball, object? other);
    void Handle(IBall ball, object? other, object? context = null);
}