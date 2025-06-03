namespace Breakout.GameComponents.Hazards;

using System;
using System.Numerics;
using Breakout;
using Breakout.Events.HazardEvents;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
/// <summary>
/// Factory class for creating different hazard entities based on type.
/// </summary>
public class HazardFactory : IHazardFactory {
    /// <inheritdoc/>
    public HazardEntity CreateHazard(String effectType, Vector2 position) {
        IHazardEffect effect;
        string imagePath;

        switch (effectType) {
            case "Slowness":
                effect = new SlownessEffect(0.5f, 5); // Half speed
                imagePath = "Breakout.Assets.Images.Slowness.png";
                break;
            case "ReduceTime":
                effect = new ReduceTimeEffect(10); // Duration of 10 sec
                // Don't know what to use as a image for this
                imagePath = "Breakout.Assets.Images.ReduceTime.png";
                break;
            case "LoseLife":
                effect = new LoseLifeEffect(1); // Losing 1 life
                imagePath = "Breakout.Assets.Images.LoseLife.png";
                break;
            default:
                throw new ArgumentException("Unknown hazard effect type");
        }
        var shape = new StationaryShape(position, new Vector2(0.1f, 0.1f));
        var image = new Image(imagePath);
        return new HazardEntity(shape, image, effect);
    }
}