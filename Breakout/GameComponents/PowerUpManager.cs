
namespace Breakout.GameComponents;

using Breakout.Entities;
using Breakout.Events;
using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using System.Numerics;

public class PowerUpManager {
    private EntityContainer<PowerUpEntity> activePowerUps = new EntityContainer<PowerUpEntity>();

    public PowerUpManager() {
        BreakoutBus.GetBus().Subscribe<PowerUpSpawnEvent>(OnPowerUpSpawn);
        BreakoutBus.GetBus().Subscribe<PowerUpCollectedEvent>(OnPowerUpCollected);
    }

    private void OnPowerUpSpawn(PowerUpSpawnEvent evt) {
        var image = new Image($"Breakout.Assets.Images.{evt.Type}.png");
        var powerup = new PowerUpEntity(new Vector2(evt.X, evt.Y), new Vector2(0.05f, 0.05f), image, evt.Type);
        activePowerUps.AddEntity(powerup);
    }
    private void OnPowerUpCollected(PowerUpCollectedEvent evt) {
        Console.WriteLine($"Power-up with type {evt.Type} collected");
    }

    public void Update(Player player) {
        activePowerUps.Iterate(powerUp => {
            powerUp.Move();
            if (powerUp.Shape.Position.Y + powerUp.Shape.Extent.Y < 0.0f) {
                powerUp.DeleteEntity();
                return;
            }
            if (powerUp.CollidesWith(player)) {
                BreakoutBus.GetBus().RegisterEvent(new PowerUpCollectedEvent(powerUp.Type));
                powerUp.DeleteEntity();
            }
        });
    }

    public void Render(WindowContext context) {
        activePowerUps.RenderEntities(context);
    }

    public void Reset() {
        activePowerUps.ClearContainer();
    }
}