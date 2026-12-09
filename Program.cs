namespace ShapeApp;
static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        using var form = new MainForm();
        if (args is ["--verify", var evidence]) { form.Verify(evidence); return; }
        Application.Run(form);
    }
}
