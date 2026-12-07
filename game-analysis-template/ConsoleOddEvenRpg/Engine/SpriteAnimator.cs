namespace ConsoleOddEvenRpg.Engine;

public class SpriteAnimator : Component
{
    private readonly List<string[]> _frames;
    public float FrameInterval { get; set; }
    public ConsoleColor Color { get; set; }
    public bool IsPlaying { get; set; } = true;

    private float _timer;
    public int CurrentFrameIndex { get; private set; }

    public string[] CurrentFrame => _frames[CurrentFrameIndex];

    // 스프라이트 크기(논리 셀 단위: 가로 2문자 = 1논리칸)
    public int SpriteLogicalWidth
    {
        get
        {
            int maxChars = 0;
            foreach (var line in CurrentFrame)
            {
                if (line.Length > maxChars) maxChars = line.Length;
            }
            return Math.Max(1, (maxChars + 1) / 2);
        }
    }

    public int SpriteLogicalHeight => Math.Max(1, CurrentFrame.Length);

    public SpriteAnimator(List<string[]> frames, float frameInterval = 0.25f, ConsoleColor color = ConsoleColor.White)
    {
        if (frames == null || frames.Count == 0)
            throw new ArgumentException("최소 1개 이상의 스프라이트 프레임이 필요합니다.");

        _frames = frames;
        FrameInterval = frameInterval;
        Color = color;
    }

    public override void Update()
    {
        if (!IsPlaying || _frames.Count <= 1) return;

        _timer += Time.DeltaTime;
        if (_timer >= FrameInterval)
        {
            _timer -= FrameInterval;
            CurrentFrameIndex = (CurrentFrameIndex + 1) % _frames.Count;
        }
    }

    public override void Render(DoubleBufferRenderer renderer)
    {
        renderer.DrawSprite(Owner.GridX, Owner.GridY, CurrentFrame, Color);
    }
}
