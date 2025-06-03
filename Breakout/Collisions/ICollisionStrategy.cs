using Breakout.Entities.Ball;
using DIKUArcade.Entities;

public interface ICollisionStrategy {
    bool CanHandle(IBall ball, object? other);
    void Handle(IBall ball, object? other, object? context = null);
}