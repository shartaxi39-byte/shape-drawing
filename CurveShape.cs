namespace ShapeApp;
public sealed class CurveShape(Rectangle bounds, Color color) : Shape(bounds, color)
{
    private readonly PointF[] points = Enumerable.Range(0, 5).Select(i =>
        new PointF(bounds.Left + bounds.Width * (.1f + i * .2f),
            bounds.Top + bounds.Height * (.2f + .6f * Random.Shared.NextSingle()))).ToArray();
    public override string Name => "Curve";
    public override void Draw(Graphics g)
    {
        using var pen = MakePen();
        g.DrawCurve(pen, points, 0.35f);
        base.Draw(g);
    }
}
