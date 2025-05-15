namespace Breakout.GameComponents.Hazards;

using System.Numerics;

public interface IHazardFactory {
    HazardEntity CreateHazard(string effectType, Vector2 position);
}