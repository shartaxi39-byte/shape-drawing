namespace ShapeApp;
public class Shape(Rectangle bounds, Color color)
{
    protected Rectangle Bounds { get; } = bounds;
    public int X => Bounds.X;
    public int Y => Bounds.Y;
    public int Width => Bounds.Width;
    public int Height => Bounds.Height;
    public Color Color { get; } = color;
    public virtual string Name => "Дүрс";
    public virtual void Draw(Graphics g)
    {
        using var brush = new SolidBrush(Color);
        using var font = new Font("Segoe UI", 8);
        g.DrawString(Name, font, brush, X, Y + Height + 2);
    }
    protected Pen MakePen() => new(Color, 2);
    protected Brush MakeFill() => new SolidBrush(Color.FromArgb(60, Color));
}
