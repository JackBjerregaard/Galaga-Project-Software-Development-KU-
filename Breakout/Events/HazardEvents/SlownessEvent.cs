namespace Breakout.Events.HazardEvents;

using Breakout.Entities;

/// <summary>
///  Event triggered to restore original player speed after slowness wears off
/// </summary>
public class SlownessEvent {
    /// <summary>
    /// The player affected by the slowness
    /// </summary>
    public Player Player {
        get;
    }
    /// <summary>
    /// The player's original horizontal velocity before slowness was apploed
    /// </summary>
    public float OriginalVelocity {
        get;
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="SlownessEvent"/> class.
    /// </summary>
    /// <param name="player">The player affected by the slowness.</param>
    /// <param name="originalVelocity">The player's original horizontal velocity before slowness was applied.</param>
    public SlownessEvent(Player player, float originalVelocity) {
        Player = player;
        OriginalVelocity = originalVelocity;
    }
}
