using ConsoleOddEvenRpg.Engine;
using ConsoleOddEvenRpg.Game;

namespace ConsoleOddEvenRpg.Scenes;

public class ResultScene : Scene
{
    private readonly GameObject _heroObj;

    public ResultScene()
    {
        var p = GameSession.Player;
        _heroObj = new GameObject("ResultHero", "Decor", 17, 9);
        _heroObj.AddComponent(new SpriteAnimator(
            SpriteLibrary.GetCharacterFrames(p.Job), 0.3f, p.Color));
    }

    public override void Update()
    {
        _heroObj.Update();

        // 타이틀로 복귀
        if (Input.GetKeyDown(ConsoleKey.Enter) || Input.GetKeyDown(ConsoleKey.Spacebar))
        {
            SceneManager.ChangeScene(new TitleScene());
        }
    }

    public override void Render(DoubleBufferRenderer renderer)
    {
        var p = GameSession.Player;
        ConsoleColor bannerColor = GameSession.IsVictory ? ConsoleColor.Green : ConsoleColor.Red;
        string bannerText = GameSession.IsVictory ? "★ STAGE CLEAR - 최종 승리! ★" : "✖ GAME OVER - 전투 패배 ✖";

        renderer.DrawText(10, 3, "====================================", bannerColor);
        renderer.DrawText(11, 4, bannerText, bannerColor);
        renderer.DrawText(10, 5, "====================================", bannerColor);

        renderer.DrawText(6, 7, GameSession.EndReason, ConsoleColor.White);

        _heroObj.Render(renderer);

        renderer.DrawText(11, 14, $"선택 직업 : {p.JobName}", p.Color);
        renderer.DrawText(11, 15, $"처치한 적 : {p.Wins} 마리", ConsoleColor.White);
        renderer.DrawText(11, 16, $"최종 점수 : {p.TotalScore} 점", ConsoleColor.Yellow);

        renderer.DrawText(9, 19, ">> [ENTER] 또는 [SPACE] 를 눌러 타이틀로 <<", ConsoleColor.Cyan);
    }
}
