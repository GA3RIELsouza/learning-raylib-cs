namespace LearningRaylibCs;

internal class Program
{
    [STAThread]
    public static void Main()
    {
#if DEBUG
        R.SetTraceLogLevel(TraceLogLevel.All);
#else
        R.SetTraceLogLevel(TraceLogLevel.Warning);
#endif

        R.SetTargetFPS(60);
        R.InitWindow(800, 480, "Hello, world!");

        while (!R.WindowShouldClose())
        {
            R.BeginDrawing();
            R.ClearBackground(Color.White);

            R.DrawText("Hello, world!", 12, 12, 20, Color.Black);
            R.DrawFPS(12, 36);

            R.EndDrawing();
        }

        R.WindowShouldClose();
    }
}
