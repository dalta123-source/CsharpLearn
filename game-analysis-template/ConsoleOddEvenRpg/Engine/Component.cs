namespace ConsoleOddEvenRpg.Engine;

public abstract class Component
{
    public GameObject Owner { get; internal set; } = null!;

    public virtual void Update() { }
    public virtual void Render(DoubleBufferRenderer renderer) { }
}
