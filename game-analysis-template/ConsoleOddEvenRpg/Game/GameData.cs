namespace ConsoleOddEvenRpg.Game;

public enum JobType
{
    Swordsman,   // 검사
    Archer,      // 궁수
    Inquisitor   // 이단심문관
}

public class PlayerStats
{
    public JobType Job { get; set; }
    public string JobName { get; set; } = "";
    public string TitleDesc { get; set; } = "";
    public int MaxHp { get; set; }
    public int Hp { get; set; }
    public int Attack { get; set; }
    public int BonusMultiplier { get; set; }
    public ConsoleColor Color { get; set; }
    public int Wins { get; set; }
    public int TotalScore { get; set; }

    public static PlayerStats Create(JobType job)
    {
        return job switch
        {
            JobType.Swordsman => new PlayerStats
            {
                Job = JobType.Swordsman,
                JobName = "검사",
                TitleDesc = "균형 잡힌 체력과 강인한 검술을 지닌 전사",
                MaxHp = 120,
                Hp = 120,
                Attack = 24,
                BonusMultiplier = 2,
                Color = ConsoleColor.Cyan
            },
            JobType.Archer => new PlayerStats
            {
                Job = JobType.Archer,
                JobName = "궁수",
                TitleDesc = "예리한 통찰력으로 치명적인 화살을 쏘는 사수",
                MaxHp = 95,
                Hp = 95,
                Attack = 30,
                BonusMultiplier = 2,
                Color = ConsoleColor.Green
            },
            JobType.Inquisitor => new PlayerStats
            {
                Job = JobType.Inquisitor,
                JobName = "이단심문관",
                TitleDesc = "신성한 심판으로 홀짝의 운명을 꿰뚫는 심문관",
                MaxHp = 105,
                Hp = 105,
                Attack = 27,
                BonusMultiplier = 2,
                Color = ConsoleColor.Yellow
            },
            _ => throw new ArgumentOutOfRangeException(nameof(job))
        };
    }
}

public static class GameSession
{
    public static PlayerStats Player { get; set; } = PlayerStats.Create(JobType.Swordsman);
    public static bool IsVictory { get; set; }
    public static string EndReason { get; set; } = "";
    public static float SavedTownX { get; set; } = 18f;
    public static float SavedTownY { get; set; } = 12f;
    public static HashSet<string> DefeatedEnemies { get; } = new();

    public static void Reset(JobType job)
    {
        Player = PlayerStats.Create(job);
        IsVictory = false;
        EndReason = "";
        SavedTownX = 18f;
        SavedTownY = 12f;
        DefeatedEnemies.Clear();
    }
}
