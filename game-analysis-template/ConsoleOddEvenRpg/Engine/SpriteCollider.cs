namespace ConsoleOddEvenRpg.Engine;

// 스프라이트 크기에 자동으로 맞춰 충돌 영역을 계산하는 컴포넌트
public class SpriteCollider : Component
{
    public bool IsTrigger { get; set; }
    public int PaddingX { get; set; }
    public int PaddingY { get; set; }

    public SpriteCollider(bool isTrigger = false, int paddingX = 0, int paddingY = 0)
    {
        IsTrigger = isTrigger;
        PaddingX = paddingX;
        PaddingY = paddingY;
    }

    public (int Left, int Top, int Right, int Bottom) GetBounds(float overrideX, float overrideY)
    {
        int gx = (int)MathF.Round(overrideX);
        int gy = (int)MathF.Round(overrideY);

        var animator = Owner.GetComponent<SpriteAnimator>();
        int width = animator != null ? animator.SpriteLogicalWidth : 1;
        int height = animator != null ? animator.SpriteLogicalHeight : 1;

        int left = gx + PaddingX;
        int top = gy + PaddingY;
        int right = gx + Math.Max(1, width - PaddingX);
        int bottom = gy + Math.Max(1, height - PaddingY);

        return (left, top, right, bottom);
    }

    public (int Left, int Top, int Right, int Bottom) GetBounds()
        => GetBounds(Owner.X, Owner.Y);

    public bool Intersects(SpriteCollider other, float myOverrideX, float myOverrideY)
    {
        if (!Owner.IsActive || !other.Owner.IsActive) return false;

        var a = GetBounds(myOverrideX, myOverrideY);
        var b = other.GetBounds();

        return a.Left < b.Right &&
               a.Right > b.Left &&
               a.Top < b.Bottom &&
               a.Bottom > b.Top;
    }

    public bool Intersects(SpriteCollider other)
        => Intersects(other, Owner.X, Owner.Y);
}
