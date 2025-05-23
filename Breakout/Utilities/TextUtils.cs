namespace Breakout.Utilities;

using System.Numerics;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;



public static class TextUtils {
    public static void CenterTextX(Text text) {
        var extent = text.Extent;
        var centeredX = 0.5f - extent.X / 2;
        text.Position = new Vector2(centeredX, text.Position.Y);
    }
    public static void RenderCenteredX(Text text, WindowContext context) {
        text.Render(context);
        CenterTextX(text);
        text.Render(context);
    }
}