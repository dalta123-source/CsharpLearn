namespace ConsoleOddEvenRpg.Game;

// 모든 이스케이프 백슬래시는 \ 로 표기
public static class SpriteLibrary
{
    public static List<string[]> GetCharacterFrames(JobType job)
    {
        return job switch
        {
            JobType.Swordsman => new List<string[]>
            {
                new[]
                {
                    " (O) /",
                    "/|#|/ ",
                    " / \\  "
                },
                new[]
                {
                    " (O)| ",
                    "/|#|\\ ",
                    " | |  "
                }
            },
            JobType.Archer => new List<string[]>
            {
                new[]
                {
                    " (^) )",
                    "<|+|)>",
                    " / \\  "
                },
                new[]
                {
                    " (^)| ",
                    "<|+|-\\",
                    " | |  "
                }
            },
            JobType.Inquisitor => new List<string[]>
            {
                new[]
                {
                    " [+] *",
                    "/|V|/ ",
                    " / \\  "
                },
                new[]
                {
                    " [+]| ",
                    "/|V|\\ ",
                    " | |  "
                }
            },
            _ => throw new ArgumentOutOfRangeException(nameof(job))
        };
    }

    public static List<string[]> GetSlimeFrames() => new()
    {
        new[]
        {
            " .--. ",
            "( o.o)",
            "/____\\"
        },
        new[]
        {
            "      ",
            " .--. ",
            "(o.o )"
        }
    };

    public static List<string[]> GetHereticKnightFrames() => new()
    {
        new[]
        {
            " /\\ /\\",
            "<(X_X)>",
            " \\/|||\\"
        },
        new[]
        {
            " \\/ \\/",
            "<(X_X)>",
            " ||||| "
        }
    };

    public static List<string[]> GetDarkBossFrames() => new()
    {
        new[]
        {
            "/\\_/\\ ",
            "(O_O)!",
            "/|#|\\ ",
            "/   \\ "
        },
        new[]
        {
            "\\_/\\_/ ",
            "(O_O) ",
            "\\|#|/ ",
            " | |  "
        }
    };

    public static List<string[]> GetHouseFrames() => new()
    {
        new[]
        {
            "  /\\  ",
            " /  \\ ",
            "/____\\",
            "| [] |",
            "|____|"
        }
    };

    public static List<string[]> GetFountainFrames() => new()
    {
        new[]
        {
            "  ~*  ",
            " (~~) ",
            "[====]"
        },
        new[]
        {
            "  *~  ",
            " (~~) ",
            "[====]"
        }
    };

    public static List<string[]> GetDiceFrames() => new()
    {
        new[]
        {
            "+----+",
            "| *  |",
            "|  * |",
            "+----+"
        },
        new[]
        {
            "+----+",
            "| ** |",
            "| ** |",
            "+----+"
        },
        new[]
        {
            "+----+",
            "| * *|",
            "|* * |",
            "+----+"
        }
    };
}
