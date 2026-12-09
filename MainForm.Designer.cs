#nullable disable
namespace ShapeApp;
partial class MainForm
{
    private MenuStrip mainMenu;
    private ToolStripMenuItem fileMenu, closeMenuItem, shapeMenu, clearMenuItem;
    private ToolStripMenuItem lineMenuItem, rectangleMenuItem, circleMenuItem, pieMenuItem, polygonMenuItem, curveMenuItem;
    private Panel canvas;
    private void InitializeComponent()
    {
        mainMenu = new MenuStrip();
        fileMenu = new ToolStripMenuItem();
        closeMenuItem = new ToolStripMenuItem();
        shapeMenu = new ToolStripMenuItem();
        clearMenuItem = new ToolStripMenuItem();
        lineMenuItem = new ToolStripMenuItem();
        rectangleMenuItem = new ToolStripMenuItem();
        circleMenuItem = new ToolStripMenuItem();
        pieMenuItem = new ToolStripMenuItem();
        polygonMenuItem = new ToolStripMenuItem();
        curveMenuItem = new ToolStripMenuItem();
        canvas = new Panel();
        SuspendLayout();
        fileMenu.Text = "Файл";
        closeMenuItem.Text = "Хаах";
        closeMenuItem.Click += closeMenuItem_Click;
        fileMenu.DropDownItems.Add(closeMenuItem);
        shapeMenu.Text = "Дүрс";
        lineMenuItem.Name = "lineMenuItem";
        lineMenuItem.Text = "Шулуун";
        lineMenuItem.Click += lineMenuItem_Click;
        rectangleMenuItem.Name = "rectangleMenuItem";
        rectangleMenuItem.Text = "Тэгш өнцөгт";
        rectangleMenuItem.Click += rectangleMenuItem_Click;
        circleMenuItem.Name = "circleMenuItem";
        circleMenuItem.Text = "Дугуй";
        circleMenuItem.Click += circleMenuItem_Click;
        pieMenuItem.Name = "pieMenuItem";
        pieMenuItem.Text = "Pie";
        pieMenuItem.Click += pieMenuItem_Click;
        polygonMenuItem.Name = "polygonMenuItem";
        polygonMenuItem.Text = "Polygon";
        polygonMenuItem.Click += polygonMenuItem_Click;
        curveMenuItem.Name = "curveMenuItem";
        curveMenuItem.Text = "Curve";
        curveMenuItem.Click += curveMenuItem_Click;
        clearMenuItem.Text = "Цэвэрлэх";
        clearMenuItem.Click += clearMenuItem_Click;
        shapeMenu.DropDownItems.AddRange(new ToolStripItem[] { lineMenuItem, rectangleMenuItem, circleMenuItem, pieMenuItem, polygonMenuItem, curveMenuItem, clearMenuItem });
        mainMenu.Items.AddRange(new ToolStripItem[] { fileMenu, shapeMenu });
        mainMenu.Name = "mainMenu";
        canvas.Name = "canvas";
        canvas.BackColor = Color.White;
        canvas.Dock = DockStyle.Fill;
        canvas.Paint += canvas_Paint;
        canvas.Resize += canvas_Resize;
        Controls.Add(canvas);
        Controls.Add(mainMenu);
        MainMenuStrip = mainMenu;
        ClientSize = new Size(860, 530);
        MinimumSize = new Size(420, 300);
        Text = "Лаб 07 · ShapeApp";
        StartPosition = FormStartPosition.CenterScreen;
        ResumeLayout(false);
        PerformLayout();
    }
}
