using ConsoleDanmaku.Engine;

namespace ConsoleDanmaku.Game;

public class Bullet
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
    public float Vx { get; set; }
    public float Vy { get; set; }
    public float Vz { get; set; }
    public bool IsPlayerBullet { get; set; }
    public int Damage { get; set; } = 10;
    public SpriteAnimator Sprite { get; }
    public BoxCollider Collider { get; }
    public bool Active { get; set; } = true;

    public Bullet(float x, float y, float vx, float vy, bool isPlayer, ConsoleColor color, string glyph = "🔹")
    {
        X = x;
        Y = y;
        Vx = vx;
        Vy = vy;
        IsPlayerBullet = isPlayer;
        Sprite = new SpriteAnimator(new List<SpriteFrame>
        {
            new(new[] { new[] { glyph } }, color)
        }, 1f);
        Collider = new BoxCollider(1, 1);
        Collider.SyncWithSprite(X, Y, Sprite.CurrentFrame);
    }

    public void Update(float dt, ViewMode view, int width, int height)
    {
        Sprite.Update(dt);
        if (view == ViewMode.TopView)
        {
            X += Vx * dt;
            Y += Vy * dt;
        }
        else
        {
            Z += (IsPlayerBullet ? 0.85f : -0.65f) * dt;
            X += Vx * dt * 0.6f;
            float horizonY = 6f;
            float groundY = height - 4f;
            float t = Math.Clamp(1f - Z, 0f, 1f);
            Y = horizonY + (groundY - horizonY) * t;
            if (Z < -0.1f || Z > 1.2f) Active = false;
        }

        if (X < 0 || X >= width || Y < 0 || Y >= height)
            Active = false;

        Collider.SyncWithSprite(X, Y, Sprite.CurrentFrame);
    }
}

public class Particle
{
    public float X, Y, Vx, Vy, Life;
    public string Glyph;
    public ConsoleColor Color;

    public Particle(float x, float y, float vx, float vy, float life, string glyph, ConsoleColor color)
    {
        X = x; Y = y; Vx = vx; Vy = vy; Life = life; Glyph = glyph; Color = color;
    }

    public void Update(float dt)
    {
        X += Vx * dt;
        Y += Vy * dt;
        Life -= dt;
    }
}

public class Enemy
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; } = 0.8f;
    public float Vx { get; set; }
    public float Vy { get; set; }
    public int Hp { get; set; }
    public int MaxHp { get; set; }
    public bool IsBoss { get; set; }
    public string Name { get; set; } = "";
    public SpriteAnimator Sprite { get; }
    public BoxCollider Collider { get; }
    public float ShootTimer { get; set; }
    public float FlashTimer { get; set; }
    public bool Active => Hp > 0;

    public Enemy(float x, float y, int hp, bool isBoss, SpriteAnimator sprite, string name = "악령")
    {
        X = x; Y = y; Hp = hp; MaxHp = hp; IsBoss = isBoss; Sprite = sprite; Name = name;
        Collider = new BoxCollider(sprite.CurrentFrame.Width, sprite.CurrentFrame.Height);
        Collider.SyncWithSprite(X, Y, Sprite.CurrentFrame);
    }

    public void Update(float dt, ViewMode view, int width, int height, float totalTime)
    {
        Sprite.Update(dt);
        if (FlashTimer > 0f) FlashTimer -= dt;

        if (IsBoss)
        {
            X = (width / 2f - Sprite.CurrentFrame.Width / 2f) + MathF.Sin(totalTime * 1.8f) * 14f;
            Y = view == ViewMode.TopView ? 4f + MathF.Cos(totalTime * 1.2f) * 1.5f : 5f;
        }
        else
        {
            if (view == ViewMode.TopView)
            {
                X += Vx * dt;
                Y += Vy * dt;
                if (X < 2 || X > width - 5) Vx = -Vx;
                if (Y > height - 3) Hp = 0;
            }
            else
            {
                Z -= 0.18f * dt;
                X += Vx * dt * 0.5f;
                if (X < 3 || X > width - 6) Vx = -Vx;
                float t = Math.Clamp(1f - Z, 0f, 1f);
                Y = 5f + (height - 9f) * t;
                if (Z <= 0.05f) Hp = 0;
            }
        }

        Collider.SyncWithSprite(X, Y, Sprite.CurrentFrame);
    }
}

public class HealItem
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }
    public int HealAmount { get; }
    public SpriteAnimator Sprite { get; }
    public BoxCollider Collider { get; }
    public bool Active { get; set; } = true;

    public HealItem(float x, float y, float z, int healAmount)
    {
        X = x;
        Y = y;
        Z = z;
        HealAmount = healAmount;
        Sprite = new SpriteAnimator(new List<SpriteFrame>
        {
            new(new[] { new[] { "💖" } }, ConsoleColor.Green),
            new(new[] { new[] { "💚" } }, ConsoleColor.White)
        }, 4f);
        Collider = new BoxCollider(1, 1);
        Collider.SyncWithSprite(X, Y, Sprite.CurrentFrame);
    }

    public void Update(float dt, ViewMode view, int width, int height)
    {
        Sprite.Update(dt);
        if (view == ViewMode.TopView)
        {
            Y += 7f * dt;
        }
        else
        {
            Z -= 0.35f * dt;
            float t = Math.Clamp(1f - Z, 0f, 1f);
            Y = 6f + (height - 10f) * t;
            if (Z < -0.1f) Active = false;
        }

        if (Y >= height - 1) Active = false;
        Collider.SyncWithSprite(X, Y, Sprite.CurrentFrame);
    }
}
