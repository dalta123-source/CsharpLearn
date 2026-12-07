namespace ConsoleOddEvenRpg.Engine;

public class GameObject
{
    public string Name { get; set; }
    public string Tag { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
    public bool IsActive { get; set; } = true;

    public int GridX => (int)MathF.Round(X);
    public int GridY => (int)MathF.Round(Y);

    private readonly List<Component> _components = new();

    public GameObject(string name, string tag = "Default", float x = 0, float y = 0)
    {
        Name = name;
        Tag = tag;
        X = x;
        Y = y;
    }

    public T AddComponent<T>(T component) where T : Component
    {
        component.Owner = this;
        _components.Add(component);
        return component;
    }

    public T? GetComponent<T>() where T : Component
    {
        foreach (var comp in _components)
        {
            if (comp is T typed) return typed;
        }
        return null;
    }

    public void Update()
    {
        if (!IsActive) return;
        foreach (var comp in _components)
        {
            comp.Update();
        }
    }

    public void Render(DoubleBufferRenderer renderer)
    {
        if (!IsActive) return;
        foreach (var comp in _components)
        {
            comp.Render(renderer);
        }
    }
}
