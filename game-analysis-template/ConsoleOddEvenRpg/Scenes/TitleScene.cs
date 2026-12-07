using ConsoleOddEvenRpg.Engine;
using ConsoleOddEvenRpg.Game;

namespace ConsoleOddEvenRpg.Scenes;

public class TitleScene : Scene
{
    private readonly GameObject _bannerLogo;
    private float _blinkTimer;
    private bool _showPrompt = true;

    public TitleScene()
    {
        // 타이틀용 애니메이션 오브젝트 (이단심문관 스프라이트)
        _bannerLogo = new GameObject("TitleHero", "Decor", 17, 11);
        _bannerLogo.AddComponent(new SpriteAnimator(
            SpriteLibrary.GetCharacterFrames(JobType.Inquisitor), 0.35f, ConsoleColor.Yellow));
    }

    public override void OnEnter()
    {
        _blinkTimer = 0f;
        _showPrompt = true;
    }

    public override void Update()
    {
        _bannerLogo.Update();

        _blinkTimer += Time.DeltaTime;
        if (_blinkTimer >= 0.5f)
        {
            _blinkTimer = 0f;
            _showPrompt = !_showPrompt;
        }

        // 키를 눌렀다 뗄 때(GetKeyUp) 또는 누르는 순간(GetKeyDown) 반응
        if (Input.GetKeyDown(ConsoleKey.Enter) || Input.GetKeyDown(ConsoleKey.Spacebar))
        {
            SceneManager.ChangeScene(new CharacterSelectScene());
        }
    }

    public override void Render(DoubleBufferRenderer renderer)
    {
        // 외곽 테두리 (논리 해상도 38 x 22)
        for (int x = 0; x < renderer.LogicalWidth; x++)
        {
            renderer.DrawCell(x, 0, "==", ConsoleColor.DarkYellow);
            renderer.DrawCell(x, renderer.LogicalHeight - 1, "==", ConsoleColor.DarkYellow);
        }
        for (int y = 1; y < renderer.LogicalHeight - 1; y++)
        {
            renderer.DrawCell(0, y, "||", ConsoleColor.DarkYellow);
            renderer.DrawCell(renderer.LogicalWidth - 1, y, "||", ConsoleColor.DarkYellow);
        }

        renderer.DrawText(8, 3, "==========================================", ConsoleColor.Yellow);
        renderer.DrawText(8, 4, "   [ 운명의 홀짝 RPG : ODD & EVEN ]      ", ConsoleColor.Cyan);
        renderer.DrawText(8, 5, "==========================================", ConsoleColor.Yellow);

        renderer.DrawText(9, 7, "검사 / 궁수 / 이단심문관의 마을 모험", ConsoleColor.White);
        renderer.DrawText(9, 8, "난수 주사위의 홀과 짝을 꿰뚫어 승리하라!", ConsoleColor.Gray);

        _bannerLogo.Render(renderer);

        if (_showPrompt)
        {
            renderer.DrawText(9, 16, ">> [ENTER] 또는 [SPACE] 를 눌러 시작 <<", ConsoleColor.Green);
        }

        renderer.DrawText(7, 19, "조작법: 마을 이동(WASD) | 달리기(Shift 유지)", ConsoleColor.DarkGray);
    }
}
