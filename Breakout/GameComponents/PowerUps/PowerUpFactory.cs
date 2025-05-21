namespace Breakout.GameComponents.PowerUps;

using System;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using System.Numerics;
using Breakout.GameComponents.PowerUps.ConcretePowerUps;

public class PowerUpFactory : IPowerUpFactory {
    public PowerUpEntity CreatePowerUp(string effectType, Vector2 position) {
        IPowerUp effect;
        string imagePath;

        switch (effectType) {
            case "ExtraLife":
                effect = new IncrementLivesEffect();
                imagePath = "Breakout.Assets.Images.ExtraLife.png";
                break;
/*             case "PlayerSpeed":
                effect = new PlayerSpeedEffect(2.0f, 10.0f); // 2x speed for 10 seconds
                imagePath = "Breakout.Assets.Images.PlayerSpeed.png";
                break;
            case "DoubleSpeed":
                effect = new DoubleSpeedEffect(2.0f, 10.0f); // 2x ball speed for 10 seconds
                imagePath = "Breakout.Assets.Images.DoubleSpeed.png";
                break;
            case "InfiniteBalls":
                effect = new InfiniteBallsEffect(15.0f); // 15 seconds
                imagePath = "Breakout.Assets.Images.InfiniteBalls.png";
                break;
            case "SplitBall":
                effect = new SplitBallEffect();
                imagePath = "Breakout.Assets.Images.SplitBall.png";
                break; */
            default:
                throw new ArgumentException($"Unknown power-up type: {effectType}");
        }

        var shape = new StationaryShape(position, new Vector2(0.1f, 0.1f));
        var image = new Image(imagePath);
        return new PowerUpEntity(shape, image, effect);
    }
}
