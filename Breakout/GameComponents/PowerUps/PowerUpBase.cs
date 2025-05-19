namespace Breakout.GameComponents.PowerUps;

using Breakout.Entities;
using DIKUArcade.Entities;
using Breakout.Timers;
using Breakout.GameComponents.PowerUps;

public abstract class InstantPowerUpEffect : IPowerUp {
    public bool IsInstant => true;
    public float Duration => 0f;

    public abstract void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null);

    public void Deactivate(Player player, EntityContainer<Ball> balls) {

    }
}

public abstract class TimedPowerUps : IPowerUp {
    public float duration {
        get;
        protected set;
    }
    public bool IsInstant => false;
    public float Duration => duration;

    protected TimedPowerUps(float duration) {
        this.duration = duration;
    }
    public abstract void applyPowerUp(Player player, EntityContainer<Ball> balls, LevelTimer? timer = null);
    public abstract void Deactivate(Player player, EntityContainer<Ball> balls); 
}