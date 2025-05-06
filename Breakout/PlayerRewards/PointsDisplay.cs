namespace Breakout.PlayerRewards;

using System;
using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;

public class PointsDisplay : Entity {
    private Text text;
    private PointsManager pointsManager;

    public PointsDisplay(PointsManager manager, IBaseImage backgroundImage, Shape shape)
        : base(shape, backgroundImage) {
        pointsManager = manager;

        text = new Text($"Points: {pointsManager.TotalPoints}", new Vector2(0.40f, 0.95f), 0.70f);
        text.SetColor(255, 255, 255); // Set color to white
    }

    public void Render(WindowContext context) {
        base.RenderEntity(context);
        text.Render(context);
    }

    public void Update() {
        text.SetText($"Points: {pointsManager.TotalPoints}");
    }
}