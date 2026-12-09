namespace ConsoleDanmaku.Engine;

public class SpriteFrame
{
    // 각 행은 논리 셀 단위 문자열 배열 (1원소 = 가로 2칸, 세로 1칸 비율 보정)
    public string[][] Rows { get; }
    public ConsoleColor Color { get; }
    public int Width => Rows.Length > 0 ? Rows[0].Length : 0;
    public int Height => Rows.Length;

    public SpriteFrame(string[][] rows, ConsoleColor color = ConsoleColor.White)
    {
        Rows = rows;
        Color = color;
    }
}

public class SpriteAnimator
{
    private readonly List<SpriteFrame> _frames;
    private readonly float _frameDuration;
    private float _timer;
    public int CurrentIndex { get; private set; }
    public SpriteFrame CurrentFrame => _frames[CurrentIndex];

    public SpriteAnimator(List<SpriteFrame> frames, float fps = 6f)
    {
        _frames = frames;
        _frameDuration = 1f / Math.Max(0.1f, fps);
    }

    public void Update(float dt)
    {
        if (_frames.Count <= 1) return;
        _timer += dt;
        if (_timer >= _frameDuration)
        {
            _timer -= _frameDuration;
            CurrentIndex = (CurrentIndex + 1) % _frames.Count;
        }
    }

    public void Draw(DoubleBuffer buf, int lx, int ly, ConsoleColor? overrideColor = null)
    {
        var frame = CurrentFrame;
        var col = overrideColor ?? frame.Color;
        for (int r = 0; r < frame.Height; r++)
        {
            for (int c = 0; c < frame.Width; c++)
            {
                string cell = frame.Rows[r][c];
                if (cell != "  " && !string.IsNullOrEmpty(cell))
                {
                    buf.DrawCell(lx + c, ly + r, cell, col);
                }
            }
        }
    }
}
