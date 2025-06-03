namespace Breakout.GameComponents;

using System.Numerics;
using Breakout.Entities;
using Breakout.Events;
using Breakout.Handlers;
using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;

public class FallingEntityManager {
    private EntityContainer<FallingEntity> fallingEntities = new EntityContainer<FallingEntity>();

    public FallingEntityManager() {
        BreakoutBus.GetBus().Subscribe<PowerUpSpawnEvent>(OnPowerUpSpawn);
        BreakoutBus.GetBus().Subscribe<HazardSpawnEvent>(OnHazardSpawn);

        BreakoutBus.GetBus().Subscribe<PowerUpCollectedEvent>(OnPowerUpCollected);
        BreakoutBus.GetBus().Subscribe<HazardCollectedEvent>(OnHazardCollected);
    }

    private void OnPowerUpSpawn(PowerUpSpawnEvent evt) {
        try {
            var image = new Image($"Breakout.Assets.Images.{evt.Type}.png");
            var entity = new FallingPowerUpEntity(
            new Vector2(evt.X, evt.Y),
            new Vector2(0.05f, 0.05f),
            image,
            evt.Type);
            fallingEntities.AddEntity(entity);
        } catch (Exception e) {
            Console.WriteLine($"[ERROR] Could not load power-up image '{evt.Type}': {e.Message}");
        }

    }

    private void OnHazardSpawn(HazardSpawnEvent evt) {
        try {
            var image = new Image($"Breakout.Assets.Images.{evt.Type}.png");
            var entity = new FallingHazardEntity(
                new Vector2(evt.X, evt.Y),
                new Vector2(0.05f, 0.05f),
                image,
                evt.Type);
            fallingEntities.AddEntity(entity);
        } catch (Exception e) {
            Console.WriteLine($"[ERROR] Could not load hazard image '{evt.Type}': {e.Message}");
        }
    }

    private void OnPowerUpCollected(PowerUpCollectedEvent evt) {
        //now handled by PowerUpEventHandler
    }
    private void OnHazardCollected(HazardCollectedEvent evt) {
        HazardHandler.HandleHazardCollected(evt);
    }

    public void Update(Player player) {
        fallingEntities.Iterate(entity => {
            entity.Move();
            if (entity.Shape.Position.Y + entity.Shape.Extent.Y < 0.0f) {
                entity.DeleteEntity();
                return;
            }
            if (!entity.Collected && entity.CollidesWith(player)) {
                entity.OnCollect();
                entity.MarkCollected(); // Prevent duplicate OnCollect
                entity.DeleteEntity();
            }
        });
    }

    public void Render(WindowContext context) {
        fallingEntities.RenderEntities(context);
    }

    public void Reset() {
        fallingEntities.ClearContainer();
    }
    public int CountActiveEntities() {
        return fallingEntities.CountEntities();
    }

    public float GetFirstEntityY() {
        foreach (Entity entity in fallingEntities) {
            return entity.Shape.Position.Y;
        }
        return 0f;
    }
    public void AddEntity(FallingEntity entity) {
        fallingEntities.AddEntity(entity);
    }
}