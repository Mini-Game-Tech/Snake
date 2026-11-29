using System;

namespace Snake.Screen;

public sealed class ScreenManager
{
    private IScreen? _current;

    public void ChangeScreen(IScreen nextScreen)
    {
        ArgumentNullException.ThrowIfNull(nextScreen);
        _current?.Exit();
        _current = nextScreen;
        _current!.Enter();
    }

    public void Update(float dt) => _current?.Update(dt);
    public void Draw() => _current?.Draw();
}