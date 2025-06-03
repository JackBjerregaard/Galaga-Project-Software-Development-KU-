namespace Breakout.GameComponents.PowerUps;

using System.Numerics;

public interface IPowerUpFactory {
    PowerUpEntity CreatePowerUp(string effectType, Vector2 position);
    IEffect CreateEffect(string effectType);
}