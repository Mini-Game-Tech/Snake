using System.Numerics;
using Raylib_cs;
using Snake.Audio;
using Snake.Rendering;

namespace Snake.Screen;

public sealed class HowToPlayScreen : IScreen
{
    private readonly ScreenManager _screenManager;
    private readonly AudioManager _audio;

    private float _animTime;
    private int _currentPage = 0;
    private readonly int _totalPages;

    // Pagine di istruzioni
    private readonly string[][] _pages = new string[][]
    {
        new string[]
        {
            "WELCOME TO SNAKE ARCADE!",
            "",
            "YOUR GOAL:",
            "EAT THE FOOD TO GROW",
            "AVOID HITTING YOURSELF OR WALLS",
            "COLLECT ALL FOOD TO WIN!",
            "",
            "CONTROLS:",
            "W / UP ARROW - MOVE UP",
            "S / DOWN ARROW - MOVE DOWN",
            "A / LEFT ARROW - MOVE LEFT",
            "D / RIGHT ARROW - MOVE RIGHT",
            "M - MUTE / UNMUTE SOUND",
            "F1 - TOGGLE CRT SHADER",
            "",
            "COLLECT THE GLOWING FOOD",
            "FOR EXTRA POINTS!"
        },
        new string[]
        {
            "POWER-UPS & SPECIALS",
            "",
            "AS YOU PLAY, YOU'LL NOTICE:",
            "• SPEED INCREASES AS YOU EAT MORE",
            "• PARTICLE EFFECTS ON EACH MEAL",
            "• SHAKE WHEN YOU TURN QUICKLY",
            "• VICTORY WHEN ALL Food IS EATEN",
            "• GAME OVER ON COLLISION",
            "",
            "STRATEGY TIPS:",
            "• PLAN AHEAD - THINK 3-4 MOVES",
            "• DON'T GET CORNERED",
            "• COLLECT PATTERNS FOR BONUSES",
            "• THE SNAKE GETS FASTER OVER TIME",
            "",
            "PRESS ANY KEY TO CONTINUE →"
        }
    };

    public HowToPlayScreen(ScreenManager screenManager, AudioManager audio)
    {
        _screenManager = screenManager;
        _audio = audio;
        _totalPages = _pages.Length;
    }

    public void Enter() => _animTime = 0f;

    public void Exit() { }

    public void Update(float dt)
    {
        _animTime += dt;

        // Navigate pages with Up/Down or Space
        if (Raylib.IsKeyPressed(KeyboardKey.Up) || Raylib.IsKeyPressed(KeyboardKey.Down) ||
            Raylib.IsKeyPressed(KeyboardKey.Space) || Raylib.IsKeyPressed(KeyboardKey.Enter))
        {
            _currentPage++;
            if (_currentPage >= _totalPages) _currentPage = 0;
            _audio.PlayTurn();
        }

        // Go back with Escape or B
        if (Raylib.IsKeyPressed(KeyboardKey.Escape) || Raylib.IsKeyPressed(KeyboardKey.B))
        {
            _screenManager.ChangeScreen(new MainMenuScreen(_screenManager, _audio));
        }
    }

    public void Draw()
    {
        int w = Raylib.GetScreenWidth();
        int h = Raylib.GetScreenHeight();
        int cx = w / 2;

        // Sfondo graduale
        for (int y = 0; y < h; y++)
        {
            float t = (float)y / h;
            Color c = Color.Lerp(new Color(14, 17, 24, 255), new Color(22, 27, 38, 255), t);
            Raylib.DrawLine(0, y, w, y, c);
        }

        // Intro title
        int titleY = (int)(h * 0.1f);
        PixelFont.DrawCentered("HOW TO PLAY", cx, titleY, 24, new Color(74, 222, 128));

        // Pagina corrente
        int pageY = (int)(h * 0.25f);
        int startX = cx - 180;
        int lineHeight = 22;

        for (int i = 0; i < _pages[_currentPage].Length; i++)
        {
            string line = _pages[_currentPage][i];
            if (string.IsNullOrEmpty(line)) { pageY += lineHeight * 2; continue; }

            Color lineColor;
            if (line.StartsWith("WELCOME") || line.StartsWith("CONTROLS") ||
                line.StartsWith("COLLECT") || line.StartsWith("STRATEGY"))
            {
                lineColor = new Color(74, 222, 128);
            }
            else if (line.StartsWith("YOUR GOAL:") || line.StartsWith("POWER-UPS") ||
                     line.StartsWith("AS YOU PLAY"))
            {
                lineColor = new Color(251, 189, 50);
            }
            else
            {
                lineColor = new Color(241, 245, 249);
            }

            PixelFont.DrawCentered(line, cx, pageY + i * lineHeight, 5, lineColor);
        }

        // Page indicator
        PixelFont.DrawCentered($"PAGE {_currentPage + 1} OF {_totalPages}", cx, h - 80, 4, new Color(148, 163, 184));

        // Back instruction
        PixelFont.DrawCentered("PRESS ESC OR B TO RETURN MENU", cx, h - 40, 3, new Color(100, 120, 140));
    }
}