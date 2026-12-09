namespace ShapeApp;
public sealed class CircleShape(Rectangle bounds, Color color) : Shape(bounds, color)
{
    
    public override string Name => "Дугуй";
    public override void Draw(Graphics g)
    {
        using var pen = MakePen();
        using var brush = MakeFill(); g.FillEllipse(brush, Bounds); g.DrawEllipse(pen, Bounds);
        base.Draw(g);
    }
}
