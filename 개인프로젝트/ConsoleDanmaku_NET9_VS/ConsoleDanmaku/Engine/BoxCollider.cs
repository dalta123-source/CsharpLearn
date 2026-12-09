namespace ConsoleDanmaku.Engine;

public class BoxCollider
{
    public float X { get; set; }
    public float Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public BoxCollider(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public void SyncWithSprite(float x, float y, SpriteFrame frame)
    {
        X = x;
        Y = y;
        Width = frame.Width;
        Height = frame.Height;
    }

    public bool Intersects(BoxCollider other)
    {
        return X < other.X + other.Width &&
               X + Width > other.X &&
               Y < other.Y + other.Height &&
               Y + Height > other.Y;
    }
}
