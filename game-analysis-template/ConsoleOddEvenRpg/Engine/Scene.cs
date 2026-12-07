namespace ConsoleOddEvenRpg.Engine;

public abstract class Scene
{
    public virtual void OnEnter() { }
    public virtual void OnExit() { }
    public abstract void Update();
    public abstract void Render(DoubleBufferRenderer renderer);
}
