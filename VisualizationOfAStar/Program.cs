namespace VisualizationOfAStar;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        var options = new MapGeneratorOptions 
        { 
            Width = 25, 
            Height = 25, 
            Noise = 0.05f 
        };
        var generator = new MapGenerator(options);
        string[,] maze = generator.Generate();
        
        Point start = new Point(0, 0);
        Point finish = new Point(20, 20);
        
        
        Application.Run(new AStarForm(maze, start, finish));
    }
}