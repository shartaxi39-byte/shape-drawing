namespace ShapeApp;
public sealed class PieShape(Rectangle bounds, Color color) : Shape(bounds, color)
{
    private readonly int start = Random.Shared.Next(360); private readonly int sweep = Random.Shared.Next(55, 295);
    public override string Name => "Pie";
    public override void Draw(Graphics g)
    {
        using var pen = MakePen();
        using var brush = MakeFill(); g.FillPie(brush, Bounds, start, sweep); g.DrawPie(pen, Bounds, start, sweep);
        base.Draw(g);
    }
}
