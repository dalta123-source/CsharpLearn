namespace ConsoleDanmaku.Game;

public record RankEntry(string CharacterName, string DifficultyName, int Score, DateTime Date);

public static class ScoreManager
{
    private static readonly List<RankEntry> _records = new()
    {
        new RankEntry("무녀", "어려움", 45000, DateTime.Now.AddDays(-2)),
        new RankEntry("스님", "보통", 32000, DateTime.Now.AddDays(-1)),
        new RankEntry("신부", "쉬움", 18000, DateTime.Now)
    };

    public static void AddRecord(CharacterType ch, Difficulty diff, int score)
    {
        string cName = ch switch
        {
            CharacterType.Miko => "무녀",
            CharacterType.Priest => "신부",
            _ => "스님"
        };
        string dName = diff switch
        {
            Difficulty.Easy => "쉬움",
            Difficulty.Normal => "보통",
            Difficulty.Hard => "어려움",
            _ => "매우 어려움"
        };
        _records.Add(new RankEntry(cName, dName, score, DateTime.Now));
    }

    public static List<RankEntry> GetTopRanks(int count = 5)
    {
        return _records.OrderByDescending(r => r.Score).Take(count).ToList();
    }

    public static int GetRankOfScore(int score)
    {
        var ordered = _records.OrderByDescending(r => r.Score).ToList();
        int idx = ordered.FindIndex(r => r.Score == score);
        return idx >= 0 ? idx + 1 : ordered.Count + 1;
    }
}
