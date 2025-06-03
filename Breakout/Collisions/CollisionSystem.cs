namespace Breakout.Collisions;

using Breakout.Blocks;
using Breakout.Entities;
using Breakout.Entities.Ball;
using Breakout.PlayerRewards;
using DIKUArcade.Entities;



public class CollisionSystem {
    private readonly List<ICollisionStrategy> strategies;

    public CollisionSystem(List<ICollisionStrategy> strategies) {
        this.strategies = strategies ?? throw new ArgumentNullException(nameof(strategies));
    }

    public void HandleCollision(IBall ball, object? other, object? context = null) {
        foreach (var strategy in strategies) {
            if (strategy.CanHandle(ball, other)) {
                strategy.Handle(ball, other, context);
                break;
            }
        }
    }
}