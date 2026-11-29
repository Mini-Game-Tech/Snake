using Raylib_cs;
using Snake.Audio;
using Snake.Screen;

namespace Snake;

internal static class Program
{
    private const int InitialWidth = 900;
    private const int InitialHeight = 900;
    private const int TargetFps = 120;

    private static void Main()
    {
        Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.ResizableWindow);
        Raylib.InitWindow(InitialWidth, InitialHeight, "Snake");
        Raylib.InitAudioDevice();
        Raylib.SetTargetFPS(TargetFps);

        using var audio = new AudioManager();
        var screenManager = new ScreenManager();
        screenManager.ChangeScreen(new PlayScreen(audio));

        while (!Raylib.WindowShouldClose())
        {
            // Clamp dt per stabilita fisica/logica in caso di pause o resize
            float dt = Math.Min(Raylib.GetFrameTime(), 0.05f);

            screenManager.Update(dt);

            Raylib.BeginDrawing();
            screenManager.Draw();
            Raylib.EndDrawing();
        }

        if (Raylib.IsAudioDeviceReady())
        {
            Raylib.CloseAudioDevice();
        }

        Raylib.CloseWindow();
    }
}