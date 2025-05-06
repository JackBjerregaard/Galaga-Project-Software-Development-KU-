namespace BreakoutTests.EntityTests;
using System;
using System.Numerics;
using Breakout.Blocks;
using Breakout.Blocks.Types;
using Breakout.Entities;
using Breakout.PlayerRewards;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Physics;
using NUnit.Framework;

    [TestFixture]
    public class BallTests {
        private Ball ball;
        private DynamicShape ballShape;
        private Player player;
        private EntityContainer<Block> blocks;

        [SetUp]
        public void SetUp() {
            ballShape = new DynamicShape(new Vector2(0.5f, 0.1f), new Vector2(0.03f, 0.03f));
            ball = new Ball(ballShape, new NoImage());

            player = new Player(
                new DynamicShape(new Vector2(0.45f, 0.05f), new Vector2(0.1f, 0.02f)),
                new NoImage()
            );

            blocks = new EntityContainer<Block>();
        }

        [Category("Specification 1.2: X-Boundary Reflection")]
        [Test]
        public void leftBoundaryTest() {
            ball.Launch();
            float velocityX = ballShape.Velocity.X;
            float velocityY = ballShape.Velocity.Y;
            
            ballShape.Position = new Vector2(-0.001f, 0.5f);
            ball.Move();

            Assert.That(ballShape.Velocity.X, Is.EqualTo(-velocityX));
            Assert.That(ballShape.Velocity.Y, Is.EqualTo(velocityY));
        }

        [Category("Specification 1.2: X-Boundary Reflection")]
        [Test]
        public void RightBoundaryTest() {
            ball.Launch();
            Vector2 initialVelocity = ballShape.Velocity;
            ballShape.Position = new Vector2(0.98f, 0.5f);

            ball.Move();

            Assert.That(ballShape.Velocity.X, Is.EqualTo(-initialVelocity.X));
            Assert.That(ballShape.Velocity.Y, Is.EqualTo(initialVelocity.Y));
        }

        [Category("Specification 1.3: Y-Boundary Reflection")]
        [Test]
        public void TopBoundaryTest() {
            ball.Launch();
            Vector2 initialVelocity = ballShape.Velocity;
            ballShape.Position = new Vector2(0.5f, 0.98f);

            ball.Move();

            Assert.That(ballShape.Velocity.X, Is.EqualTo(initialVelocity.X));
            Assert.That(ballShape.Velocity.Y, Is.EqualTo(-initialVelocity.Y));
        }

        [Category("Specification 1.1: Ball Reset On Bottom Exit")]
        [Test]
        public void BottomBoundaryReset() {
            ball.Launch();
            Vector2 startPosition = new Vector2(ballShape.Position.X, ballShape.Position.Y);
            ballShape.Position = new Vector2(0.5f, -0.05f);

            ball.Move();

            Assert.That(ballShape.Position.X, Is.EqualTo(startPosition.X).Within(0.0001f));
            Assert.That(ballShape.Position.Y, Is.EqualTo(startPosition.Y).Within(0.0001f));
            Assert.That(ballShape.Velocity.X, Is.EqualTo(0));
            Assert.That(ballShape.Velocity.Y, Is.EqualTo(0));
        }

        [Category("Specification R.2: Ball-Block Collision")]
        [Test]
        public void BallBlockCollisionTest() {
            var pointsManager = new PointsManager();
            var blockShape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.05f));
            var block = new Block(blockShape, new NoImage(), health: 1, value: 100);
            blocks.AddEntity(block);

            ballShape.Position = new Vector2(0.5f, 0.461f);
            ball.Launch();
            ballShape.Velocity = new Vector2(0, 0.015f);

            ball.BlockCollision(blocks, pointsManager);

            Assert.That(block.Health, Is.EqualTo(0));
            Assert.That(block.IsDeleted(), Is.True);
            Assert.That(pointsManager.TotalPoints, Is.EqualTo(100));
        }

        [Category("Specification R.2: Ball-Block Collision")]
        [Test]
        public void BallBlockCollisionDirectionTest() {
            var blockShape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.05f));
            var block = new Block(blockShape, new NoImage(), health: 2, value: 100);
            blocks.AddEntity(block);

            ballShape.Position = new Vector2(0.5f, 0.445f);
            Vector2 initialVelocity = new Vector2(0, 0.05f);
            ball.Launch();
            ballShape.Velocity = initialVelocity;

            ball.BlockCollision(blocks, new PointsManager());

            Assert.That(ballShape.Velocity.Y, Is.LessThan(0));
            Assert.That(Vector2.Dot(initialVelocity, ballShape.Velocity), Is.LessThan(0));
        }

        [Category("Specification R.2: Ball-Block Collision")]
        [Test]
        public void HardenedBlockCollisionTest() {
            var pointsManager = new PointsManager();
            var blockShape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.05f));
            var originalImage = new NoImage();
            var damagedImage = new NoImage();
            var hardenedBlock = new HardenedBlock(blockShape, originalImage, damagedImage);
            blocks.AddEntity(hardenedBlock);

            ballShape.Position = new Vector2(0.5f, 0.461f);
            ball.Launch();
            ballShape.Velocity = new Vector2(0, 0.015f);

            ball.BlockCollision(blocks, pointsManager);

            Assert.That(hardenedBlock.Health, Is.EqualTo(1));
            Assert.That(hardenedBlock.Image, Is.EqualTo(damagedImage));
            Assert.That(hardenedBlock.IsDeleted(), Is.False);
        }

        [Category("Specification R.2: Ball-Block Collision")]
        [Test]
        public void UnbreakableBlockCollisionTest() {
            var pointsManager = new PointsManager();
            var blockShape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.05f));
            var unbreakableBlock = new UnbreakableBlock(blockShape, new NoImage());
            blocks.AddEntity(unbreakableBlock);

            ballShape.Position = new Vector2(0.5f, 0.461f);
            ball.Launch();
            ballShape.Velocity = new Vector2(0, 0.015f);

            ball.BlockCollision(blocks, pointsManager);

            Assert.That(unbreakableBlock.Health, Is.EqualTo(int.MaxValue));
            Assert.That(unbreakableBlock.IsDeleted(), Is.False);
            Assert.That(pointsManager.TotalPoints, Is.EqualTo(0));
        }
        
        [Category("Specification R.3: Constant Speed")]
        [Test]
        public void BallLaunchConstantSpeedTest() {
            ball.Launch();
            
            float velocityMagnitude = ballShape.Velocity.Length();
            Assert.That(velocityMagnitude, Is.EqualTo(0.015f).Within(0.0001f));
        }
        
        [Category("Specification R.3: Constant Speed")]
        [Test]
        public void BallBoundaryCollisionConstantSpeedTest() {
            ball.Launch();
            
            float initialSpeed = ballShape.Velocity.Length();
            
            ballShape.Position = new Vector2(-0.001f, 0.5f);
            ball.Move();
            
            float speedAfterXCollision = ballShape.Velocity.Length();
            Assert.That(speedAfterXCollision, Is.EqualTo(initialSpeed).Within(0.0001f));
            
            ballShape.Position = new Vector2(0.5f, 0.98f);
            ball.Move();
            
            float speedAfterYCollision = ballShape.Velocity.Length();
            Assert.That(speedAfterYCollision, Is.EqualTo(initialSpeed).Within(0.0001f));
        }
        
        [Category("Specification R.3: Constant Speed")]
        [Test]
        public void BallBlockCollisionConstantSpeedTest() {
            var pointsManager = new PointsManager();
            var blockShape = new StationaryShape(new Vector2(0.5f, 0.5f), new Vector2(0.1f, 0.05f));
            var block = new Block(blockShape, new NoImage(), health: 1, value: 100);
            blocks.AddEntity(block);
            
            ball.Launch();
            ballShape.Velocity = new Vector2(0, 0.015f);
            float initialSpeed = ballShape.Velocity.Length();
            
            ballShape.Position = new Vector2(0.5f, 0.461f);
            
            ball.BlockCollision(blocks, pointsManager);
            
            float speedAfterCollision = ballShape.Velocity.Length();
            Assert.That(speedAfterCollision, Is.EqualTo(initialSpeed).Within(0.0001f));
        }
        
        [Category("Specification R.3: Constant Speed")]
        [Test]
        public void BallPlayerCollisionConstantSpeedTest() {
            ball.Launch();
            ballShape.Velocity = new Vector2(0, -0.015f);
            float initialSpeed = ballShape.Velocity.Length();
            
            ballShape.Position = new Vector2(0.5f, 0.07f);
            
            ball.PlayerCollision(player);
            
            float speedAfterCollision = ballShape.Velocity.Length();
            Assert.That(speedAfterCollision, Is.EqualTo(initialSpeed).Within(0.0001f));
        }
        
        [Category("Specification R.4: Anti-Stuck Trajectory")]
        [Test]
        public void BallCenterPaddleCollisionTest() {
            ball.Launch();
            ballShape.Velocity = new Vector2(0, -0.015f);
            
            ballShape.Position = new Vector2(0.5f, 0.075f);
            
            ball.PlayerCollision(player);
            
            Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0));
            Assert.That(Math.Abs(ballShape.Velocity.X), Is.LessThan(0.0075f));
        }
        
        [Category("Specification R.4: Anti-Stuck Trajectory")]
        [Test]
        public void BallLeftPaddleCollisionTest() {
            ball.Launch();
            ballShape.Velocity = new Vector2(0, -0.015f);
            
            ballShape.Position = new Vector2(0.46f, 0.075f);
            
            ball.PlayerCollision(player);
            
            Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0));
            Assert.That(ballShape.Velocity.X, Is.GreaterThan(0));
        }
        
        [Category("Specification R.4: Anti-Stuck Trajectory")]
        [Test]
        public void BallRightPaddleCollisionTest() {
            ball.Launch();
            ballShape.Velocity = new Vector2(0, -0.015f);
            
            ballShape.Position = new Vector2(0.54f, 0.075f);
            
            ball.PlayerCollision(player);
            
            Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0));
            Assert.That(ballShape.Velocity.X, Is.LessThan(0));
        }
        
        [Category("Specification R.4: Anti-Stuck Trajectory")]
        [Test]
        public void DifferentPaddlePositionsTest() {
            ball.Launch();
            
            Vector2 position1 = new Vector2(0.46f, 0.075f);
            Vector2 position2 = new Vector2(0.5f, 0.075f);
            Vector2 position3 = new Vector2(0.54f, 0.075f);
            
            ballShape.Velocity = new Vector2(0, -0.015f);
            ballShape.Position = position1;
            ball.Activate();  
            ball.PlayerCollision(player);
            Vector2 velocity1 = ballShape.Velocity;
            
            ballShape.Velocity = new Vector2(0, -0.015f);
            ballShape.Position = position2;
            ball.Activate(); 
            ball.PlayerCollision(player);
            Vector2 velocity2 = ballShape.Velocity;
            
            ballShape.Velocity = new Vector2(0, -0.015f);
            ballShape.Position = position3;
            ball.Activate();  
            ball.PlayerCollision(player);
            Vector2 velocity3 = ballShape.Velocity;
            
            Assert.That(velocity1.X, Is.Not.EqualTo(velocity2.X).Within(0.0001f));
            Assert.That(velocity2.X, Is.Not.EqualTo(velocity3.X).Within(0.0001f));
            Assert.That(velocity1.X, Is.Not.EqualTo(velocity3.X).Within(0.0001f));
        }
        
        [Category("Specification R.4: Anti-Stuck Trajectory")]
        [Test]
        public void PaddleHitProportionalDeflectionTest() {
            ball.Launch();
            
            ballShape.Velocity = new Vector2(0, -0.015f);
            ballShape.Position = new Vector2(0.46f, 0.075f);
            ball.Activate();
            ball.PlayerCollision(player);
            Vector2 leftVelocity = ballShape.Velocity;
            
            ballShape.Velocity = new Vector2(0, -0.015f);
            ballShape.Position = new Vector2(0.5f, 0.075f);
            ball.Activate();
            ball.PlayerCollision(player);
            Vector2 centerVelocity = ballShape.Velocity;
            
            ballShape.Velocity = new Vector2(0, -0.015f);
            ballShape.Position = new Vector2(0.54f, 0.075f);
            ball.Activate();
            ball.PlayerCollision(player);
            Vector2 rightVelocity = ballShape.Velocity;
            
            Assert.That(leftVelocity.X, Is.Not.EqualTo(rightVelocity.X).Within(0.0001f));
            
            Assert.That(leftVelocity.X * rightVelocity.X, Is.LessThan(0));
            
            Assert.That(Math.Abs(centerVelocity.X), Is.LessThan(0.01f));
            
            Assert.That(leftVelocity.Y, Is.GreaterThan(0));
            Assert.That(centerVelocity.Y, Is.GreaterThan(0));
            Assert.That(rightVelocity.Y, Is.GreaterThan(0));
            
            Assert.That(leftVelocity.Length(), Is.EqualTo(0.015f).Within(0.0001f));
            Assert.That(centerVelocity.Length(), Is.EqualTo(0.015f).Within(0.0001f));
            Assert.That(rightVelocity.Length(), Is.EqualTo(0.015f).Within(0.0001f));
        }
        
        [Category("Specification R.5: Launch Direction")]
        [Test]
        public void BallLaunchPositiveYDirectionTest() {
            for (int i = 0; i < 50; i++) {
                ball = new Ball(ballShape, new NoImage());
                ball.Launch();
                
                Assert.That(ballShape.Velocity.Y, Is.GreaterThan(0));
            }
        }
        
        [Category("Specification R.5: Launch Direction")]
        [Test]
        public void BallLaunchVerticalComponentGreaterTest() {
            for (int i = 0; i < 50; i++) {
                ball = new Ball(ballShape, new NoImage());
                ball.Launch();
                
                Assert.That(Math.Abs(ballShape.Velocity.Y), Is.GreaterThan(Math.Abs(ballShape.Velocity.X)));
            }
        }
        
        [Category("Specification R.5: Launch Direction")]
        [Test]
        public void BallLaunchMaxHorizontalComponentTest() {
            bool foundNonZeroX = false;
            
            for (int i = 0; i < 100; i++) {
                ball = new Ball(ballShape, new NoImage());
                ball.Launch();
                
                Assert.That(Math.Abs(ballShape.Velocity.X), Is.LessThan(0.01f));
                    
                if (ballShape.Velocity.X != 0) {
                    foundNonZeroX = true;
                }
            }
            
            Assert.That(foundNonZeroX, Is.True);
        }
        
        [Category("Specification R.1: Following Paddle")]
        [Test]
        public void BallFollowsPaddleTest() {
            ball = new Ball(ballShape, new NoImage());
            
            player.Shape.Position = new Vector2(0.4f, 0.05f);
            ball.FollowPaddle(player);
            
            float paddleCentre = player.Shape.Position.X + player.Shape.Extent.X / 2;
            float expectedBallX = paddleCentre - ballShape.Extent.X / 2;
            float expectedBallY = player.Shape.Position.Y + player.Shape.Extent.Y + 0.018f;
            
            Assert.That(ballShape.Position.X, Is.EqualTo(expectedBallX).Within(0.0001f));
            Assert.That(ballShape.Position.Y, Is.EqualTo(expectedBallY).Within(0.0001f));
            
            // Move the paddle and verify the ball follows
            player.Shape.Position = new Vector2(0.6f, 0.05f);
            ball.FollowPaddle(player);
            
            paddleCentre = player.Shape.Position.X + player.Shape.Extent.X / 2;
            expectedBallX = paddleCentre - ballShape.Extent.X / 2;
            
            Assert.That(ballShape.Position.X, Is.EqualTo(expectedBallX).Within(0.0001f));
            Assert.That(ballShape.Position.Y, Is.EqualTo(expectedBallY).Within(0.0001f));
        }
    }