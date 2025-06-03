namespace Breakout.GameComponents.PowerUps;

using System;
using System.Numerics;
using Breakout.GameComponents.PowerUps.PowerUpEffect;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class PowerUpFactory : IPowerUpFactory {
    public PowerUpEntity CreatePowerUp(string effectType, Vector2 position) {
        var effect = CreateEffect(effectType);
        string imagePath = $"Breakout.Assets.Images.{effectType}.png";

        var shape = new StationaryShape(position, new Vector2(0.1f, 0.1f));
        var image = new Image(imagePath);
        return new PowerUpEntity(shape, image, effect);
    }

    public IEffect CreateEffect(string effectType) {
        return effectType switch {
            "ExtraLife" => new IncrementLivesEffect(),
            "IncreaseTime" => new IncreaseTimeEffect(10),
            "SpeedPowerUp" => new DoubleSpeedEffect(2.0f, 10.0f),
            "Invincible" => new PlayerInvincibilityEffect(10.0f),
            "WidePowerUp" => new WidePlayerEffect(10.0f, 1.5f),
            _ => throw new ArgumentException($"Unknown power-up type: {effectType}")
        };
    }
}