using ConsoleDanmaku.Engine;

namespace ConsoleDanmaku.Game;

public static class SpriteLibrary
{
    // 이스케이프 문자 역슬래시는 반드시 \ 로 표현
    public static SpriteAnimator CreatePlayer(CharacterType type)
    {
        return type switch
        {
            CharacterType.Miko => new SpriteAnimator(new List<SpriteFrame>
            {
                new(new[]
                {
                    new[] { "  ", "🎀", "  " },
                    new[] { "/\\", "👘", "/\\" },
                    new[] { "  ", "||", "  " }
                }, ConsoleColor.Red),
                new(new[]
                {
                    new[] { "  ", "🎀", "  " },
                    new[] { "\\/", "👘", "\\/" },
                    new[] { "  ", "||", "  " }
                }, ConsoleColor.Magenta)
            }, 6f),

            CharacterType.Priest => new SpriteAnimator(new List<SpriteFrame>
            {
                new(new[]
                {
                    new[] { "  ", "✝️", "  " },
                    new[] { "||", "🧥", "||" },
                    new[] { "/\\", "  ", "/\\" }
                }, ConsoleColor.Cyan),
                new(new[]
                {
                    new[] { "  ", "✨", "  " },
                    new[] { "||", "🧥", "||" },
                    new[] { "\\/", "  ", "\\/" }
                }, ConsoleColor.White)
            }, 6f),

            _ => new SpriteAnimator(new List<SpriteFrame> // Monk (스님)
            {
                new(new[]
                {
                    new[] { "  ", "🟡", "  " },
                    new[] { "()", "🟤", "()" },
                    new[] { "  ", "📿", "  " }
                }, ConsoleColor.Yellow),
                new(new[]
                {
                    new[] { "✨", "🟡", "✨" },
                    new[] { "()", "🟤", "()" },
                    new[] { "  ", "📿", "  " }
                }, ConsoleColor.DarkYellow)
            }, 6f)
        };
    }

    public static SpriteAnimator CreateEnemy()
    {
        return new SpriteAnimator(new List<SpriteFrame>
        {
            new(new[]
            {
                new[] { "\\/", "👾", "\\/" },
                new[] { "  ", "🔥", "  " }
            }, ConsoleColor.Green),
            new(new[]
            {
                new[] { "/\\", "👾", "/\\" },
                new[] { "  ", "✨", "  " }
            }, ConsoleColor.DarkGreen)
        }, 5f);
    }

    public static SpriteAnimator CreateBoss(int stage)
    {
        return stage switch
        {
            1 => new SpriteAnimator(new List<SpriteFrame> // 듀라한
            {
                new(new[]
                {
                    new[] { "  ", "💀", "  ", "⚔️", "  " },
                    new[] { "/\\", "🛡️", "🐴", "🛡️", "/\\" },
                    new[] { "||", "  ", "🔥", "  ", "||" }
                }, ConsoleColor.Blue),
                new(new[]
                {
                    new[] { "💀", "  ", "  ", "⚔️", "  " },
                    new[] { "\\/", "🛡️", "🐴", "🛡️", "\\/" },
                    new[] { "||", "🔥", "  ", "🔥", "||" }
                }, ConsoleColor.Cyan)
            }, 4f),

            2 => new SpriteAnimator(new List<SpriteFrame> // 바바야가
            {
                new(new[]
                {
                    new[] { "  ", "🧙", "  ", "🧹", "  " },
                    new[] { "/\\", "🏚️", "🍲", "🏚️", "/\\" },
                    new[] { "🦵", "  ", "🔥", "  ", "🦵" }
                }, ConsoleColor.DarkMagenta),
                new(new[]
                {
                    new[] { "  ", "🧙", "✨", "🧹", "  " },
                    new[] { "\\/", "🏚️", "🍲", "🏚️", "\\/" },
                    new[] { "  ", "🦵", "🔥", "🦵", "  " }
                }, ConsoleColor.Magenta)
            }, 4f),

            3 => new SpriteAnimator(new List<SpriteFrame> // 발푸르기스의 마녀들
            {
                new(new[]
                {
                    new[] { "🧙", "  ", "🌕", "  ", "🧙" },
                    new[] { "\\/", "🔮", "⚙️", "🔮", "\\/" },
                    new[] { "  ", "🧙", "🔥", "🧙", "  " }
                }, ConsoleColor.Yellow),
                new(new[]
                {
                    new[] { "  ", "🧙", "🌕", "🧙", "  " },
                    new[] { "/\\", "⚙️", "🔮", "⚙️", "/\\" },
                    new[] { "🧙", "  ", "🔥", "  ", "🧙" }
                }, ConsoleColor.Red)
            }, 5f),

            4 => new SpriteAnimator(new List<SpriteFrame> // 강림
            {
                new(new[]
                {
                    new[] { "\\", "👁️", "👑", "👁️", "//" },
                    new[] { "⚡", "🪽", "👼", "🪽", "⚡" },
                    new[] { "  ", "//", "💠", "\\", "  " }
                }, ConsoleColor.White),
                new(new[]
                {
                    new[] { "//", "👁️", "👑", "👁️", "\\" },
                    new[] { "✨", "🪽", "👼", "🪽", "✨" },
                    new[] { "  ", "\\", "💠", "//", "  " }
                }, ConsoleColor.Yellow)
            }, 5f),

            _ => new SpriteAnimator(new List<SpriteFrame> // 5: 그림 리퍼
            {
                new(new[]
                {
                    new[] { "🌙", "━━", "💀", "  ", "  " },
                    new[] { "||", "  ", "🧥", "🕯️", "  " },
                    new[] { "//", "  ", "👻", "  ", "\\" }
                }, ConsoleColor.DarkGray),
                new(new[]
                {
                    new[] { "  ", "  ", "💀", "━━", "🌙" },
                    new[] { "  ", "🕯️", "🧥", "  ", "||" },
                    new[] { "\\", "  ", "👻", "  ", "//" }
                }, ConsoleColor.Red)
            }, 6f)
        };
    }

    public static SpriteAnimator CreateRotatingScythe()
    {
        // 시점 전환 시 회전하는 낫 애니메이션 (이스케이프 \ 사용)
        return new SpriteAnimator(new List<SpriteFrame>
        {
            new(new[]
            {
                new[] { "━━", "🌙", "  " },
                new[] { "  ", "||", "  " },
                new[] { "  ", "||", "  " }
            }, ConsoleColor.Red),
            new(new[]
            {
                new[] { "  ", "\\", "🌙" },
                new[] { "  ", "//", "  " },
                new[] { "//", "  ", "  " }
            }, ConsoleColor.Yellow),
            new(new[]
            {
                new[] { "  ", "||", "  " },
                new[] { "  ", "||", "  " },
                new[] { "  ", "🌙", "━━" }
            }, ConsoleColor.Magenta),
            new(new[]
            {
                new[] { "  ", "  ", "//" },
                new[] { "  ", "\\", "  " },
                new[] { "🌙", "//", "  " }
            }, ConsoleColor.Cyan)
        }, 12f);
    }
}
