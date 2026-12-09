namespace ShapeApp;
public sealed class RectangleShape(Rectangle bounds, Color color) : Shape(bounds, color)
{
    
    public override string Name => "Тэгш өнцөгт";
    public override void Draw(Graphics g)
    {
        using var pen = MakePen();
        using var brush = MakeFill(); g.FillRectangle(brush, Bounds); g.DrawRectangle(pen, Bounds);
        base.Draw(g);
    }
}
