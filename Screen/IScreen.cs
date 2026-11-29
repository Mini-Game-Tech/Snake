namespace Snake.Screen;

public interface IScreen
{
    void Enter();
    void Exit();
    void Update(float dt);
    void Draw();
}