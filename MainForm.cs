using System.Drawing.Drawing2D;
namespace ShapeApp;
public partial class MainForm : Form
{
    private readonly List<Shape> shapes = new();
    public MainForm() => InitializeComponent();

    private void lineMenuItem_Click(object? sender, EventArgs e) => AddShape((b, c) => new LineShape(b, c));
    private void rectangleMenuItem_Click(object? sender, EventArgs e) => AddShape((b, c) => new RectangleShape(b, c));
    private void circleMenuItem_Click(object? sender, EventArgs e) => AddShape((b, c) => new CircleShape(b, c));
    private void pieMenuItem_Click(object? sender, EventArgs e) => AddShape((b, c) => new PieShape(b, c));
    private void polygonMenuItem_Click(object? sender, EventArgs e) => AddShape((b, c) => new PolygonShape(b, c));
    private void curveMenuItem_Click(object? sender, EventArgs e) => AddShape((b, c) => new CurveShape(b, c));
    private void clearMenuItem_Click(object? sender, EventArgs e) { shapes.Clear(); canvas.Invalidate(); }
    private void closeMenuItem_Click(object? sender, EventArgs e) => Close();
    private void AddShape(Func<Rectangle, Color, Shape> factory)
    {
        var r = Random.Shared;
        int w = r.Next(40, Math.Max(41, Math.Min(161, canvas.ClientSize.Width - 10)));
        int h = r.Next(40, Math.Max(41, Math.Min(151, canvas.ClientSize.Height - 28)));
        int x = r.Next(5, Math.Max(6, canvas.ClientSize.Width - w - 5));
        int y = r.Next(5, Math.Max(6, canvas.ClientSize.Height - h - 20));
        shapes.Add(factory(new Rectangle(x, y, w, h), Color.FromArgb(r.Next(15,200),r.Next(15,180),r.Next(15,200))));
        canvas.Invalidate();
    }
    private void canvas_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        foreach (Shape sh in shapes)
            sh.Draw(e.Graphics);
    }
    private void canvas_Resize(object? sender, EventArgs e) => canvas.Invalidate();
    internal void Verify(string folder)
    {
        Show(); Application.DoEvents();
        ToolStripMenuItem[] items = { lineMenuItem, rectangleMenuItem, circleMenuItem, pieMenuItem, polygonMenuItem, curveMenuItem };
        foreach (var item in items) item.PerformClick();
        if (shapes.Count != 6 || shapes.Select(s=>s.GetType()).Distinct().Count() != 6)
            throw new InvalidOperationException("Shape menu handlers");
        shapes.Clear();
        shapes.Add(new LineShape(new Rectangle(60,35,150,130),Color.DarkCyan));
        shapes.Add(new RectangleShape(new Rectangle(315,35,150,130),Color.RoyalBlue));
        shapes.Add(new CircleShape(new Rectangle(570,35,150,130),Color.DarkOrange));
        shapes.Add(new PieShape(new Rectangle(60,245,150,130),Color.DarkViolet));
        shapes.Add(new PolygonShape(new Rectangle(315,245,150,130),Color.ForestGreen));
        shapes.Add(new CurveShape(new Rectangle(570,245,150,130),Color.Crimson));
        Directory.CreateDirectory(folder);
        using var img = new Bitmap(Width,Height);
        DrawToBitmap(img,new Rectangle(0,0,img.Width,img.Height));
        img.Save(Path.Combine(folder,"ShapeApp-Run.png"));
        clearMenuItem.PerformClick();
        if (shapes.Count!=0) throw new InvalidOperationException("Clear");
    }
}
