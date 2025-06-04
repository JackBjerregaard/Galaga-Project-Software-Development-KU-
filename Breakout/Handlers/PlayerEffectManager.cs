namespace Breakout.Handlers;

using System.Numerics;
using Breakout.Events.PowerUpEvents;
using Breakout.GameComponents.PowerUps.PowerUpEffect;
using Breakout.Utilities;
using DIKUArcade.Entities;

public class PlayerEffectManager {
    public void HandleSpeedReset(SpeedResetEvent evt) {
        DoubleSpeedEffect.ActiveTimers--;

        if (DoubleSpeedEffect.ActiveTimers <= 0) {
            evt.Player.ResetSpeedMultiplier();
            DoubleSpeedEffect.ResetEffect();
        } else {
        }
    }

    public void HandleInvincibilityEnd(PlayerInvincibilityEndEvent evt) {
        PlayerInvincibilityEffect.ActiveTimers--;

        if (PlayerInvincibilityEffect.ActiveTimers <= 0) {
            evt.Player.SetInvincible(false);
            PlayerInvincibilityEffect.ResetEffect();
        }
    }

    public void HandleWidthReset(ResetPlayerWidthEvent evt) {
        WidePlayerEffect.ActiveTimers--;

        if (WidePlayerEffect.ActiveTimers <= 0) {
            if (evt.Player.Shape is DynamicShape shape) {
                float currentCentreX = ShapeUtils.GetCentreX(shape);
                float newX = currentCentreX - evt.OriginalWidth / 2f;
                newX = Math.Clamp(newX, 0.0f, 1.0f - evt.OriginalWidth);
                shape.Position = new Vector2(newX, shape.Position.Y);
                shape.Extent = new Vector2(evt.OriginalWidth, shape.Extent.Y);
            }
            WidePlayerEffect.ResetEffect();
        }
    }
}