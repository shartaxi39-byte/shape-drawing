namespace ShapeApp;
public sealed class PolygonShape(Rectangle bounds, Color color) : Shape(bounds, color)
{
    private readonly PointF[] points = Build(bounds);
    private static PointF[] Build(Rectangle b)
    {
        int count = Random.Shared.Next(3, 9);
        double phase = Random.Shared.NextDouble() * Math.Tau;
        return Enumerable.Range(0, count).Select(i =>
        {
            double a = phase + Math.Tau * i / count;
            return new PointF(b.Left + b.Width * (.5f + .46f * (float)Math.Cos(a)),
                b.Top + b.Height * (.5f + .46f * (float)Math.Sin(a)));
        }).ToArray();
    }
    public override string Name => "Polygon";
    public override void Draw(Graphics g)
    {
        using var pen = MakePen();
        using var brush = MakeFill(); g.FillPolygon(brush, points); g.DrawPolygon(pen, points);
        base.Draw(g);
    }
}
