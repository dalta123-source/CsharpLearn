using ConsoleOddEvenRpg.Engine;
using ConsoleOddEvenRpg.Game;

namespace ConsoleOddEvenRpg.Scenes;

public class TownGameScene : Scene
{
    private readonly GameObject _player;
    private readonly SpriteCollider _playerCollider;
    private readonly List<GameObject> _worldObjects = new();
    private string _statusMessage = "마을에 도착했습니다. 몬스터에게 다가가 전투하세요!";
    private bool _isDashing = false;

    public TownGameScene()
    {
        var stats = GameSession.Player;
        _player = new GameObject("Player", "Player", GameSession.SavedTownX, GameSession.SavedTownY);
        _player.AddComponent(new SpriteAnimator(
            SpriteLibrary.GetCharacterFrames(stats.Job), 0.25f, stats.Color));
        _playerCollider = _player.AddComponent(new SpriteCollider(isTrigger: false));

        BuildTownMap();
    }

    private void BuildTownMap()
    {
        // 마을 건물(장애물 충돌체)
        AddProp("HouseLeft", "Wall", 3, 3, SpriteLibrary.GetHouseFrames(), ConsoleColor.DarkYellow, isTrigger: false);
        AddProp("HouseRight", "Wall", 30, 3, SpriteLibrary.GetHouseFrames(), ConsoleColor.DarkYellow, isTrigger: false);

        // 중앙 회복 분수대 (트리거 충돌체)
        AddProp("HealingFountain", "Fountain", 17, 6, SpriteLibrary.GetFountainFrames(), ConsoleColor.Cyan, isTrigger: true);

        // 필드 몬스터 3종 (아직 처치하지 않은 적만 배치)
        if (!GameSession.DefeatedEnemies.Contains("Slime"))
        {
            AddEnemy("Slime", "숲속 슬라임", 6, 14, 60, 14, SpriteLibrary.GetSlimeFrames(), ConsoleColor.Green, isBoss: false);
        }

        if (!GameSession.DefeatedEnemies.Contains("HereticKnight"))
        {
            AddEnemy("HereticKnight", "타락한 이단기사", 29, 13, 85, 19, SpriteLibrary.GetHereticKnightFrames(), ConsoleColor.Magenta, isBoss: false);
        }

        if (!GameSession.DefeatedEnemies.Contains("DarkBoss"))
        {
            AddEnemy("DarkBoss", "심연의 주사위 마왕", 17, 16, 120, 24, SpriteLibrary.GetDarkBossFrames(), ConsoleColor.Red, isBoss: true);
        }
    }

    private void AddProp(string name, string tag, float x, float y, List<string[]> frames, ConsoleColor color, bool isTrigger)
    {
        var obj = new GameObject(name, tag, x, y);
        obj.AddComponent(new SpriteAnimator(frames, 0.4f, color));
        obj.AddComponent(new SpriteCollider(isTrigger));
        _worldObjects.Add(obj);
    }

    private void AddEnemy(string id, string displayName, float x, float y, int hp, int atk, List<string[]> frames, ConsoleColor color, bool isBoss)
    {
        var obj = new GameObject(id, "Enemy", x, y);
        obj.AddComponent(new SpriteAnimator(frames, 0.3f, color));
        obj.AddComponent(new SpriteCollider(isTrigger: true));
        obj.AddComponent(new EnemyInfoComponent(id, displayName, hp, atk, color, isBoss));
        _worldObjects.Add(obj);
    }

    public override void Update()
    {
        // 입력 3단계 활용:
        // 1) GetKeyDown: Shift를 누르는 순간 대시 시작 알림
        if (Input.GetKeyDown(ConsoleKey.F))
        {
            _isDashing = true;
            _statusMessage = "달리기 시작! (Shift 키 유지 중)";
        }
        // 2) GetKey: Shift를 누르고 있는 동안 속도 증가
        bool shiftHeld = Input.GetKey(ConsoleKey.F);
        // 3) GetKeyUp: Shift에서 손을 떼는 순간 걷기 복귀 알림
        if (Input.GetKeyUp(ConsoleKey.F))
        {
            _isDashing = false;
            _statusMessage = "달리기 종료. 일반 속도로 걷습니다.";
        }

        float moveSpeed = shiftHeld ? 13.0f : 7.5f;
        float dx = 0f;
        float dy = 0f;

        if (Input.GetKey(ConsoleKey.W)) dy -= 1f;
        if (Input.GetKey(ConsoleKey.S)) dy += 1f;
        if (Input.GetKey(ConsoleKey.A)) dx -= 1f;
        if (Input.GetKey(ConsoleKey.D)) dx += 1f;

        // 스페이스바를 눌렀다 뗄 때(GetKeyUp) 현재 상태 확인
        if (Input.GetKeyUp(ConsoleKey.Spacebar))
        {
            int remain = 3 - GameSession.DefeatedEnemies.Count;
            _statusMessage = $"남은 적: {remain}마리 | 마왕까지 모두 처치하면 승리합니다!";
        }

        if (dx != 0f || dy != 0f)
        {
            float len = MathF.Sqrt(dx * dx + dy * dy);
            dx /= len;
            dy /= len;

            float nextX = Math.Clamp(_player.X + dx * moveSpeed * Time.DeltaTime, 1f, 34f);
            float nextY = Math.Clamp(_player.Y + dy * moveSpeed * Time.DeltaTime, 2f, 17f);

            // 스프라이트 크기 기반 충돌 체크 (X축, Y축 분리 슬라이딩 충돌)
            if (!CheckBlockingCollision(nextX, _player.Y))
            {
                _player.X = nextX;
            }
            if (!CheckBlockingCollision(_player.X, nextY))
            {
                _player.Y = nextY;
            }
        }

        _player.Update();
        foreach (var obj in _worldObjects)
        {
            obj.Update();
        }

        CheckTriggers();
    }

    private bool CheckBlockingCollision(float targetX, float targetY)
    {
        foreach (var obj in _worldObjects)
        {
            var col = obj.GetComponent<SpriteCollider>();
            if (col == null || col.IsTrigger) continue;

            if (_playerCollider.Intersects(col, targetX, targetY))
            {
                return true;
            }
        }
        return false;
    }

    private void CheckTriggers()
    {
        foreach (var obj in _worldObjects)
        {
            var col = obj.GetComponent<SpriteCollider>();
            if (col == null || !col.IsTrigger) continue;

            if (_playerCollider.Intersects(col))
            {
                if (obj.Tag == "Fountain")
                {
                    if (GameSession.Player.Hp < GameSession.Player.MaxHp)
                    {
                        GameSession.Player.Hp = GameSession.Player.MaxHp;
                        _statusMessage = "신비한 분수대의 물로 체력을 모두 회복했습니다!";
                    }
                }
                else if (obj.Tag == "Enemy")
                {
                    var enemyInfo = obj.GetComponent<EnemyInfoComponent>();
                    if (enemyInfo != null)
                    {
                        GameSession.SavedTownX = _player.X;
                        GameSession.SavedTownY = _player.Y;
                        SceneManager.ChangeScene(new BattleScene(enemyInfo));
                        return;
                    }
                }
            }
        }
    }

    public override void Render(DoubleBufferRenderer renderer)
    {
        // 상단 HUD
        var p = GameSession.Player;
        renderer.DrawText(1, 0, $"직업: {p.JobName} | HP: {p.Hp}/{p.MaxHp} | ATK: {p.Attack} | 처치: {GameSession.DefeatedEnemies.Count}/3", p.Color);

        // 마을 울타리 테두리
        for (int x = 0; x < renderer.LogicalWidth; x++)
        {
            renderer.DrawCell(x, 1, "##", ConsoleColor.DarkGreen);
            renderer.DrawCell(x, 20, "##", ConsoleColor.DarkGreen);
        }
        for (int y = 2; y < 20; y++)
        {
            renderer.DrawCell(0, y, "##", ConsoleColor.DarkGreen);
            renderer.DrawCell(renderer.LogicalWidth - 1, y, "##", ConsoleColor.DarkGreen);
        }

        // 월드 오브젝트 및 플레이어 렌더링
        foreach (var obj in _worldObjects)
        {
            obj.Render(renderer);
        }
        _player.Render(renderer);

        // 하단 안내바
        string dashLabel = _isDashing ? "[달리기 ON]" : "[걷기]";
        renderer.DrawText(1, 21, $"{dashLabel} {_statusMessage}", ConsoleColor.White);
    }
}

public class EnemyInfoComponent : Component
{
    public string EnemyId { get; }
    public string DisplayName { get; }
    public int MaxHp { get; }
    public int Attack { get; }
    public ConsoleColor Color { get; }
    public bool IsBoss { get; }

    public EnemyInfoComponent(string enemyId, string displayName, int maxHp, int attack, ConsoleColor color, bool isBoss)
    {
        EnemyId = enemyId;
        DisplayName = displayName;
        MaxHp = maxHp;
        Attack = attack;
        Color = color;
        IsBoss = isBoss;
    }
}
