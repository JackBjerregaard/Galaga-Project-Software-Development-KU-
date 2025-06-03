namespace BreakoutTests.GameComponentTests;

using System.Numerics;
using Breakout.Entities;
using Breakout.GameComponents;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using NUnit.Framework;

/// <summary>
/// Contains unit tests for the <see cref="Lives"/> class,
/// verifying correct behavior of life management logic such as
/// initialization, life loss, life gain, invincibility, and related state handling.
/// </summary>

[TestFixture]
public class LivesTest {

    private Player testPlayer;

    [SetUp]
    public void Setup() {
        testPlayer = new Player(
            new DynamicShape(new Vector2(0.435f, 0.1f), new Vector2(0.13f, 0.02f)),
            new NoImage()
        );
    }

    [Test]
    // Tests that the constructor sets correct number of lives when a positive value is provided
    public void Constructor_WithPositveValue_SetsLivesCorrectly() {

        var lives = new Lives(3);
        Assert.That(lives.GetLives(), Is.EqualTo(3));
    }

    [Test]
    // Tests that the constructor defaults to 1 life if a non-positive value is provided
    public void Constructor_WithNonPositiveValue_DefaultToOne() {

        var lives = new Lives(0);
        Assert.That(lives.GetLives(), Is.EqualTo(1));
    }

    [Test]
    // Tests that the constructor defaults to 1 life when a negative value is provided
    public void Constructor_WithNegativeValue_DefaultToOne() {
        var lives = new Lives(-5);
        Assert.That(lives.GetLives(), Is.EqualTo(1));
    }

    [Test]
    // Tests that if the ball is still active, no life is lost and the method returns true.
    public void HandleLivesLost_WhenBallIsActive_DoesNotLoseLife() {

        var lives = new Lives(3);
        var result = lives.HandleLivesLost(true);
        Assert.IsTrue(result);
        Assert.That(lives.GetLives(), Is.EqualTo(3));
    }

    [Test]
    // Tests that if the ball is inactive and player has more than 1 life one life is lost
    public void HandleLivesLost_WhenBallIsInactive_MoreThanOneLifeLeft() {

        var lives = new Lives(3);
        var result = lives.HandleLivesLost(false);
        Assert.IsTrue(result);
        Assert.That(lives.GetLives(), Is.EqualTo(2));
    }

    [Test]
    // Tests that if the ball is inactive and player has only 1 life, life is lost
    public void HandleLivesLost_WhenBallIsInactive_OnlyOneLifeLeft() {

        var lives = new Lives(1);
        var result = lives.HandleLivesLost(false);
        Assert.IsFalse(result);
        Assert.That(lives.GetLives(), Is.EqualTo(0));
    }

    [Test]
    // Tests that HandleLivesLost only reduces lives once when called multiple times without resetting
    public void HandleLivesLost_CalledTwiceWithoutReset_OnlyLosesLifeOnce() {
        var lives = new Lives(3);
        var result1 = lives.HandleLivesLost(false);
        var result2 = lives.HandleLivesLost(false);  // second call should not reduce lives again
        Assert.IsTrue(result1);
        Assert.IsTrue(result2);
        Assert.That(lives.GetLives(), Is.EqualTo(2));
    }

    [Test]
    // Tests that after calling ResetLifeLossFlag, the player can lose a life again
    public void ResetLifeLossFlag_AllowsLifeToBeLostAgain() {
        var lives = new Lives(3);
        lives.LoseLife();
        lives.ResetLifeLossFlag();
        lives.LoseLife();

        Assert.That(lives.GetLives(), Is.EqualTo(1));
    }

    [Test]
    // Tests that ResetLifeLossFlag does not increase lives, it only resets the ability to lose a life again
    public void ResetLifeLossFlag_DoesNotIncreaseLives() {
        var lives = new Lives(2);
        lives.LoseLife();
        lives.ResetLifeLossFlag();
        Assert.That(lives.GetLives(), Is.EqualTo(1));
    }

    [Test]
    // Tests that IsPlayerDead returns true when lives are 0 or less
    public void IsPlayerDead_ReturnsTrueWhenLivesZero() {
        var lives = new Lives(1);
        lives.LoseLife();

        Assert.IsTrue(lives.IsPlayerDead());
    }

    [Test]
    // Tests that IsPlayerDead returns false when player still has lives remaining
    public void IsPlayerDead_ReturnsFalseWhenLivesAboveZero() {
        var lives = new Lives(2);

        Assert.IsFalse(lives.IsPlayerDead());
    }

    [Test]
    // Tests a typical gameplay with losing lives, resetting, and handling ball active state
    public void GameplaySimulation_LoseLife_ResetLifeLossFlag_HandleLivesLost() {
        var lives = new Lives(3);

        // Ball inactive, lose life
        Assert.IsTrue(lives.HandleLivesLost(false));
        Assert.That(lives.GetLives(), Is.EqualTo(2));

        // Ball active, no life lost
        Assert.IsTrue(lives.HandleLivesLost(true));
        Assert.That(lives.GetLives(), Is.EqualTo(2));

        // Reset to allow losing life again
        lives.ResetLifeLossFlag();

        // Ball inactive, lose life again
        Assert.IsTrue(lives.HandleLivesLost(false));
        Assert.That(lives.GetLives(), Is.EqualTo(1));
    }

    [Test]
    // Tests that when player is invincible life is not lost
    public void LoseLife_PlayerIsInvincible_LifeNotLost() {
        var lives = new Lives(3);
        testPlayer.SetInvincible(true);
        lives.SetPlayer(testPlayer);

        lives.LoseLife();

        Assert.That(lives.GetLives(), Is.EqualTo(3));
    }

    [Test]
    // Tests that when player is not invincible life can be lost
    public void LoseLife_PlayerIsNotInvincible_LifeIsLost() {
        var lives = new Lives(3);
        testPlayer.SetInvincible(false);
        lives.SetPlayer(testPlayer);

        lives.LoseLife();

        Assert.That(lives.GetLives(), Is.EqualTo(2));
    }
    [Test]
    // Tests that lives are not deducted agian while justLostLife = true
    public void HandleLivesLost_JustLostLifeTrue_DoesNotLoseLife() {
        var lives = new Lives(3);
        lives.HandleLivesLost(false);
        var result = lives.HandleLivesLost(false);

        Assert.IsTrue(result);
        Assert.That(lives.GetLives(), Is.EqualTo(2));
    }
    [Test]
    // Tests that lives cannot decrement to something lower than 0
    public void LoseLife_ClampsNegativeLivesToZero() {
        var lives = new Lives(1);
        lives.SetPlayer(testPlayer);
        testPlayer.SetInvincible(false);

        lives.LoseLife();
        lives.ResetLifeLossFlag();
        lives.LoseLife();

        Assert.That(lives.GetLives(), Is.EqualTo(0)); // lives should be clamped to 0
    }

    [Test]
    // Tests that HandeLivesLost returns true and does not lose life when lives are already zero
    public void HandleLivesLost_LivesZero_ReturnsTrueWithoutLosingLife() {
        var lives = new Lives(1);
        lives.LoseLife();
        lives.ResetLifeLossFlag();

        var result = lives.HandleLivesLost(false); // Ball inactive

        Assert.IsTrue(result);
        Assert.That(lives.GetLives(), Is.EqualTo(0));
    }
}


