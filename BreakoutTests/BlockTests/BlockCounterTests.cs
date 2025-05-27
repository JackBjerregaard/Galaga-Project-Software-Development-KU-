namespace BreakoutTests.BlockTests;

using Breakout.Blocks;
using Breakout.Blocks.Types;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;
using System.Numerics;


    [TestFixture]
    public class BlockCounterTests {
        private StationaryShape shape;
        private Image image;
        private Image damagedImage;

        [SetUp]
        public void SetUp() {
            shape = new StationaryShape(new Vector2(0, 0), new Vector2(0.1f, 0.1f));
            image = new Image("BreakoutTests.Assets.Images.teal-block.png");
            damagedImage = new Image("BreakoutTests.Assets.Images.teal-block-damaged.png");
        }

        [Test]
        public void CountDestroyableBlocks_MixedTypes_ReturnsCorrectCount() {
            var container = new EntityContainer<Block>();

            container.AddEntity(new Block(shape, image, 1, 100));
            container.AddEntity(new HardenedBlock(shape, image, damagedImage));
            container.AddEntity(new UnbreakableBlock(shape, image));
            container.AddEntity(new PowerUpBlock(shape, image));
            container.AddEntity(new UnbreakableBlock(shape, image));

            int count = BlockCounter.CountDestroyableBlocks(container);

            Assert.That(count, Is.EqualTo(3));
        }
    }