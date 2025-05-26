namespace Breakout.Utilities;

using System.Numerics;
using DIKUArcade.Entities;

public static class ShapeUtils {
    public static Vector2 GetCentreVector(Shape shape) {
        return new Vector2(shape.Position.X + shape.Extent.X / 2, shape.Position.Y + shape.Extent.Y / 2);
    }
    public static float GetCentreX(Shape shape) {
        return shape.Position.X + shape.Extent.X / 2;
    }
    public static float GetCentreY(Shape shape) {
        return shape.Position.Y + shape.Extent.Y / 2;
    }
    public static float getHalfWidth(Shape shape) {
        return shape.Extent.X / 2;
    }
    public static float GetOverlapX(Shape firstShape, Shape secondShape) {
        Vector2 centre1 = GetCentreVector(firstShape);
        Vector2 centre2 = GetCentreVector(secondShape);
        return firstShape.Extent.X / 2 + secondShape.Extent.X / 2 - Math.Abs(centre1.X - centre2.X);
    }

    public static float GetOverlapY(Shape firstShape, Shape secondShape) {
        Vector2 centre1 = GetCentreVector(firstShape);
        Vector2 centre2 = GetCentreVector(secondShape);
        return firstShape.Extent.Y / 2 + secondShape.Extent.Y / 2 - Math.Abs(centre1.Y - centre2.Y);
    }
}
