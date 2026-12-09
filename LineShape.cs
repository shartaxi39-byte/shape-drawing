namespace ShapeApp;
public sealed class LineShape(Rectangle bounds, Color color) : Shape(bounds, color)
{
    private readonly bool reverse = Random.Shared.Next(2) == 1;
    public override string Name => "Шулуун";
    public override void Draw(Graphics g)
    {
        using var pen = MakePen();
        g.DrawLine(pen, X, Y + (reverse ? Height : 0), X + Width, Y + (reverse ? 0 : Height));
        base.Draw(g);
    }
}
