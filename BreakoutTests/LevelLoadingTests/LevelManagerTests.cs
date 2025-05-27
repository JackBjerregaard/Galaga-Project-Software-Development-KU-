namespace BreakoutTests.LevelLoadingTests;

using Breakout.LevelLoader;
using NUnit.Framework;


    [TestFixture]
    public class LevelManagerTests {

        [SetUp]
        public void SetUp() {
            LevelManager.ResetLevels();
        }

        [Test]
        public void LoadNextLevel_ReturnsSecondLevelAfterInitialCall() {
            // Arrange
            var firstLevel = LevelManager.GetCurrentLevel();
            Assert.That(firstLevel, Is.Not.Null, "Initial level should be loaded");

            // Act
            var secondLevel = LevelManager.LoadNextLevel();

            // Assert
            Assert.That(secondLevel, Is.Not.Null, "Second level should be loaded");
            Assert.That(secondLevel, Is.Not.EqualTo(firstLevel), "Second level should differ from the first");
        }

        [Test]
        public void LoadNextLevel_ReturnsNullAfterLastLevel() {
        // Advance past all known levels (4 in total)
            LevelManager.LoadNextLevel(); // to 2
            LevelManager.LoadNextLevel(); // to 3
            //LevelManager.LoadNextLevel(); // to 4
            var finalLevel = LevelManager.LoadNextLevel();
            Assert.That(finalLevel, Is.Not.Null, "Final level should still load");

            var beyondFinal = LevelManager.LoadNextLevel();
            Assert.That(beyondFinal, Is.Null, "Beyond-final level should return null");
        }
    }