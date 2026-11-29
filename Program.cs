using Raylib_cs;
using Snake.Audio;
using Snake.Rendering;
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
        Raylib.SetExitKey(KeyboardKey.Null); // Evita che ESC chiuda subito la finestra invece di aprire PauseScreen
        Raylib.InitAudioDevice();
        Raylib.SetTargetFPS(TargetFps);

        using var audio = new AudioManager();
        using var shaders = new Shaders();
        var screenManager = new ScreenManager();
        screenManager.ChangeScreen(new MenuScreen(screenManager, audio));

        while (!Raylib.WindowShouldClose())
        {
            float dt = Math.Min(Raylib.GetFrameTime(), 0.05f);

            if (Raylib.IsKeyPressed(KeyboardKey.F1))
                shaders.Enabled = !shaders.Enabled;

            shaders.Update(dt);
            screenManager.Update(dt);

            Raylib.BeginDrawing();
            if (shaders.Enabled)
            {
                shaders.BeginScene();
                screenManager.Draw();
                shaders.EndSceneAndPresent();
            }
            else
            {
                screenManager.Draw();
            }
            Raylib.EndDrawing();
        }

        if (Raylib.IsAudioDeviceReady())
        {
            Raylib.CloseAudioDevice();
        }

        Raylib.CloseWindow();
    }
}