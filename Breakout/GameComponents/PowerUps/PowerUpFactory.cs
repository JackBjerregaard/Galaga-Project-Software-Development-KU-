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
            case "IncreaseTime":
                effect = new MoreTimeEffect(); 
                imagePath = "Breakout.Assets.Images.IncreaseTime.png";
                break;
            case "SpeedPowerUp":
                effect = new DoubleSpeedEffect(2.0f, 10.0f); 
                imagePath = "Breakout.Assets.Images.SpeedPowerUp.png";
                break;
            case "Invincible":
                effect = new PlayerInvincibilityEffect(10.0f); 
                imagePath = "Breakout.Assets.Images.Invincible.png";
                break;
            case "WidePowerUp":
                effect = new WidePlayerEffect(10.0f, 1.5f);
                imagePath = "Breakout.Assets.Images.WidePowerUp.png";
                break;
            default:
                throw new ArgumentException($"Unknown power-up type: {effectType}");
        }

        var shape = new StationaryShape(position, new Vector2(0.1f, 0.1f));
        var image = new Image(imagePath);
        return new PowerUpEntity(shape, image, effect);
    }
}
