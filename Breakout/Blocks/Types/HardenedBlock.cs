namespace Breakout.Blocks.Types;

using Breakout.PlayerRewards;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;

public class HardenedBlock : Block {

    private IBaseImage originalImage;
    private IBaseImage damagedImage;



    public HardenedBlock(Shape shape, IBaseImage image, IBaseImage damagedImage) : base(shape, image, health: 2, value: 200) {
        originalImage = image;
        this.damagedImage = damagedImage;
    }

    public override void Hit(PointsManager pointsManager) {
        if (Health > 0) {
            Health--;

            if (Health == 1) {
                Image = damagedImage;
            }

            if (Health <= 0) {
                if (pointsManager != null && Value > 0) {
                    pointsManager.AddPoints(Value);
                }
                DeleteEntity();
            }
        }
    }
}