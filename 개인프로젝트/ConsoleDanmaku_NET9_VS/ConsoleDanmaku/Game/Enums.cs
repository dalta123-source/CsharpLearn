namespace ConsoleDanmaku.Game;

public enum GameState
{
    Title,
    CharacterSelect,
    DifficultySelect,
    Playing,
    Result
}

public enum CharacterType
{
    Miko,   // 무녀
    Priest, // 신부
    Monk    // 스님
}

public enum Difficulty
{
    Easy,     // 쉬움
    Normal,   // 보통
    Hard,     // 어려움
    VeryHard  // 매우 어려움
}

public enum ViewMode
{
    TopView,
    BackView
}
