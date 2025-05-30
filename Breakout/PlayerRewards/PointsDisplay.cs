namespace Breakout.PlayerRewards;

using System.Numerics;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;

/// <summary>
/// Visual display of the player's points on the game screen.
/// Renders the points and updates the displayed text.
/// </summary>
public class PointsDisplay : Entity {
    private readonly Text text;
    private readonly PointsManager pointsManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="PointsDisplay"/> class.
    /// </summary>
    /// <param name="pointsManager">The PointsManager instance to read points from.</param>
    /// <param name="backgroundImage">Background image of the display.</param>
    /// <param name="shape">Shape specifying position and size.</param>
    public PointsDisplay(PointsManager pointsManager, IBaseImage backgroundImage, Shape shape)
        : base(shape, backgroundImage) {
        this.pointsManager = pointsManager;
        this.text = new Text($"Points: {pointsManager.TotalPoints}", new Vector2(0.40f, 0.95f), 0.40f);
        text.SetColor(255, 255, 255);
    }

    /// <summary>
    /// Updates the displayed points text to the current total.
    /// </summary>
    public void Update() {
        text.SetText($"Points: {pointsManager.TotalPoints}");
    }

    /// <summary>
    /// Renders the points display, including background and points text.
    /// </summary>
    /// <param name="context">The window context to render on.</param>
    public void Render(WindowContext context) {
        base.RenderEntity(context);
        text.Render(context);
    }
}