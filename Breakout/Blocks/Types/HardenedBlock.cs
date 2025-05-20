namespace Breakout.Blocks.Types;

using Breakout.PlayerRewards;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using Breakout.Events;

public class HardenedBlock : Block {
    private IBaseImage originalImage;
    private IBaseImage damagedImage;

    public override BlockType Type => BlockType.Hardened;

    public HardenedBlock(Shape shape, IBaseImage image, IBaseImage damagedImage) : base(shape, image, health: 2, value: 200) {
        originalImage = image;
        this.damagedImage = damagedImage;
    }

    public override void Hit() {
        if (Health > 0) {
            Health--;

            if (Health == 1) {
                Image = damagedImage;
            }

            if (Health <= 0) {
                BreakoutBus.GetBus().RegisterEvent(new AddPointsEvent(Value));
                DeleteEntity();
            }
        }
    }
}