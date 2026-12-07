using ConsoleOddEvenRpg.Engine;
using ConsoleOddEvenRpg.Game;

namespace ConsoleOddEvenRpg.Scenes;

public class CharacterSelectScene : Scene
{
    private readonly JobType[] _jobs = { JobType.Swordsman, JobType.Archer, JobType.Inquisitor };
    private readonly PlayerStats[] _previews;
    private readonly GameObject[] _previewObjects;
    private int _selectedIndex = 0;

    public CharacterSelectScene()
    {
        _previews = new PlayerStats[_jobs.Length];
        _previewObjects = new GameObject[_jobs.Length];

        for (int i = 0; i < _jobs.Length; i++)
        {
            _previews[i] = PlayerStats.Create(_jobs[i]);
            var obj = new GameObject($"Preview_{_jobs[i]}", "Preview", 6 + i * 11, 7);
            obj.AddComponent(new SpriteAnimator(
                SpriteLibrary.GetCharacterFrames(_jobs[i]), 0.3f, _previews[i].Color));
            _previewObjects[i] = obj;
        }
    }

    public override void Update()
    {
        foreach (var obj in _previewObjects)
        {
            obj.Update();
        }

        // 누르는 순간(GetKeyDown)으로 한 칸씩 정확히 커서 이동
        if (Input.GetKeyDown(ConsoleKey.A) || Input.GetKeyDown(ConsoleKey.LeftArrow))
        {
            _selectedIndex = (_selectedIndex - 1 + _jobs.Length) % _jobs.Length;
        }
        else if (Input.GetKeyDown(ConsoleKey.D) || Input.GetKeyDown(ConsoleKey.RightArrow))
        {
            _selectedIndex = (_selectedIndex + 1) % _jobs.Length;
        }

        if (Input.GetKeyDown(ConsoleKey.Enter) || Input.GetKeyDown(ConsoleKey.Spacebar))
        {
            GameSession.Reset(_jobs[_selectedIndex]);
            SceneManager.ChangeScene(new TownGameScene());
        }
    }

    public override void Render(DoubleBufferRenderer renderer)
    {
        renderer.DrawText(10, 2, "=== 캐릭터 직업을 선택하세요 ===", ConsoleColor.Yellow);

        for (int i = 0; i < _jobs.Length; i++)
        {
            int boxX = 4 + i * 11;
            int boxY = 5;
            bool selected = (i == _selectedIndex);
            ConsoleColor borderColor = selected ? ConsoleColor.Yellow : ConsoleColor.DarkGray;

            // 선택 카드 테두리
            for (int w = 0; w < 9; w++)
            {
                renderer.DrawCell(boxX + w, boxY, "--", borderColor);
                renderer.DrawCell(boxX + w, boxY + 8, "--", borderColor);
            }
            for (int h = 1; h < 8; h++)
            {
                renderer.DrawCell(boxX, boxY + h, "| ", borderColor);
                renderer.DrawCell(boxX + 8, boxY + h, " |", borderColor);
            }

            if (selected)
            {
                renderer.DrawText(boxX + 2, boxY - 1, "▼ 선택됨 ▼", ConsoleColor.Green);
            }

            _previewObjects[i].Render(renderer);

            var stat = _previews[i];
            renderer.DrawText(boxX + 2, boxY + 6, stat.JobName, stat.Color);
            renderer.DrawText(boxX + 1, boxY + 7, $"HP:{stat.MaxHp} ATK:{stat.Attack}", ConsoleColor.White);
        }

        var current = _previews[_selectedIndex];
        renderer.DrawText(5, 15, $"[직업 설명] {current.TitleDesc}", current.Color);
        renderer.DrawText(5, 17, "고유 특성: 홀짝 예측 성공 시 기본 공격력의 2배 치명타!", ConsoleColor.Gray);
        renderer.DrawText(7, 19, "좌우 선택: [A / D] 또는 [방향키]  |  확정: [ENTER]", ConsoleColor.Green);
    }
}
