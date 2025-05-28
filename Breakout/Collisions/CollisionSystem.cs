namespace  Breakout.Collisions;

using Breakout.Blocks;
using Breakout.Entities;
using Breakout.Entities.Ball;
using Breakout.PlayerRewards;
using DIKUArcade.Entities;



public class CollisionSystem {
    private readonly BoundaryCollisionStrategy boundaryStrategy;
    private readonly PlayerCollisionStrategy playerStrategy;
    private readonly BlockCollisionStrategy blockStrategy;

    public CollisionSystem() {
        boundaryStrategy = new BoundaryCollisionStrategy();
        playerStrategy = new PlayerCollisionStrategy();
        blockStrategy = new BlockCollisionStrategy();
    }

    public void HandleBoundaries(Ball ball) {
        if (boundaryStrategy.CanHandle(ball, null)) {
            boundaryStrategy.Handle(ball, null);
        }
    }

    public void HandlePlayerCollision(Ball ball, Player player) {
        if (playerStrategy.CanHandle(ball, player)) {
            playerStrategy.Handle(ball, player);
        }
    }

    public void HandleBlockCollision(Ball ball, EntityContainer<Block> blocks, PointsManager? pointsManager = null) {
        if (blockStrategy.CanHandle(ball, blocks)) {
            blockStrategy.Handle(ball, blocks, pointsManager);
        }
    }
}