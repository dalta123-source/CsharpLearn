using ConsoleOddEvenRpg.Engine;
using ConsoleOddEvenRpg.Game;

namespace ConsoleOddEvenRpg.Scenes;

public class BattleScene : Scene
{
    private readonly EnemyInfoComponent _enemyInfo;
    private int _enemyHp;

    private readonly GameObject _playerObj;
    private readonly GameObject _enemyObj;
    private readonly GameObject _diceObj;
    private readonly SpriteAnimator _diceAnimator;

    private readonly Random _rng = new();
    private bool _isRolling = false;
    private float _rollTimer = 0f;
    private int _chosenParity = 1; // 1: 홀(ODD), 0: 짝(EVEN)
    private int _lastDiceNumber = 0;
    private string _battleLog = "적과 조우했습니다! [1] 홀(ODD) 또는 [2] 짝(EVEN)을 선택하세요.";
    private string _subLog = "예측 성공 시 2배 치명타 공격! 실패 시 적의 반격을 받습니다.";

    public BattleScene(EnemyInfoComponent enemyInfo)
    {
        _enemyInfo = enemyInfo;
        _enemyHp = enemyInfo.MaxHp;

        var p = GameSession.Player;
        _playerObj = new GameObject("BattlePlayer", "Player", 7, 9);
        _playerObj.AddComponent(new SpriteAnimator(
            SpriteLibrary.GetCharacterFrames(p.Job), 0.25f, p.Color));

        var enemyFrames = enemyInfo.EnemyId switch
        {
            "Slime" => SpriteLibrary.GetSlimeFrames(),
            "HereticKnight" => SpriteLibrary.GetHereticKnightFrames(),
            _ => SpriteLibrary.GetDarkBossFrames()
        };

        _enemyObj = new GameObject("BattleEnemy", "Enemy", 26, 9);
        _enemyObj.AddComponent(new SpriteAnimator(enemyFrames, 0.25f, enemyInfo.Color));

        _diceObj = new GameObject("Dice", "Dice", 17, 8);
        _diceAnimator = _diceObj.AddComponent(new SpriteAnimator(
            SpriteLibrary.GetDiceFrames(), 0.08f, ConsoleColor.Yellow));
        _diceAnimator.IsPlaying = false;
    }

    public override void Update()
    {
        _playerObj.Update();
        _enemyObj.Update();
        _diceObj.Update();

        if (_isRolling)
        {
            _rollTimer -= Time.DeltaTime;
            if (_rollTimer <= 0f)
            {
                _isRolling = false;
                _diceAnimator.IsPlaying = false;
                ResolveOddEvenTurn();
            }
            return;
        }

        // 홀(1 또는 O) / 짝(2 또는 E) 입력 감지
        if (Input.GetKeyDown(ConsoleKey.D1) || Input.GetKeyDown(ConsoleKey.NumPad1) || Input.GetKeyDown(ConsoleKey.O))
        {
            StartRoll(1);
        }
        else if (Input.GetKeyDown(ConsoleKey.D2) || Input.GetKeyDown(ConsoleKey.NumPad2) || Input.GetKeyDown(ConsoleKey.E))
        {
            StartRoll(0);
        }
    }

    private void StartRoll(int parity)
    {
        _chosenParity = parity;
        _isRolling = true;
        _rollTimer = 0.65f;
        _diceAnimator.IsPlaying = true;
        string pickText = parity == 1 ? "홀(ODD)" : "짝(EVEN)";
        _battleLog = $"[{pickText}] 선택! 운명의 주사위가 굴러갑니다...";
        _subLog = "";
    }

    private void ResolveOddEvenTurn()
    {
        var player = GameSession.Player;
        _lastDiceNumber = _rng.Next(1, 101); // 1~100 난수 생성
        int actualParity = _lastDiceNumber % 2;
        string parityStr = actualParity == 1 ? "홀수" : "짝수";

        if (actualParity == _chosenParity)
        {
            int damage = player.Attack * player.BonusMultiplier;
            _enemyHp = Math.Max(0, _enemyHp - damage);
            player.TotalScore += damage * 10;
            _battleLog = $"주사위 [{_lastDiceNumber} ({parityStr})] 적중! {damage} 치명타 피해!";
            _subLog = $"{player.JobName}의 일격이 {_enemyInfo.DisplayName}에게 명중했습니다!";
        }
        else
        {
            int enemyDmg = _enemyInfo.Attack;
            player.Hp = Math.Max(0, player.Hp - enemyDmg);
            _battleLog = $"주사위 [{_lastDiceNumber} ({parityStr})] 예측 실패! {enemyDmg} 피해를 입었습니다!";
            _subLog = $"{_enemyInfo.DisplayName}의 반격이 적중했습니다!";
        }

        CheckBattleOutcome();
    }

    private void CheckBattleOutcome()
    {
        var player = GameSession.Player;

        if (player.Hp <= 0)
        {
            GameSession.IsVictory = false;
            GameSession.EndReason = $"{_enemyInfo.DisplayName}에게 패배하여 쓰러졌습니다...";
            SceneManager.ChangeScene(new ResultScene());
            return;
        }

        if (_enemyHp <= 0)
        {
            GameSession.DefeatedEnemies.Add(_enemyInfo.EnemyId);
            player.Wins++;
            player.TotalScore += _enemyInfo.IsBoss ? 1000 : 300;

            if (_enemyInfo.IsBoss || GameSession.DefeatedEnemies.Count >= 3)
            {
                GameSession.IsVictory = true;
                GameSession.EndReason = "심연의 주사위 마왕을 물리치고 마을에 평화를 되찾았습니다!";
                SceneManager.ChangeScene(new ResultScene());
            }
            else
            {
                // 마을로 복귀 (분수대에서 회복 가능)
                SceneManager.ChangeScene(new TownGameScene());
            }
        }
    }

    public override void Render(DoubleBufferRenderer renderer)
    {
        var p = GameSession.Player;

        // 상단 전투 헤더
        renderer.DrawText(10, 1, "=== [ 홀짝 운명 배틀 ] ===", ConsoleColor.Yellow);

        // 좌측 플레이어 상태
        renderer.DrawText(3, 4, $"[{p.JobName}]", p.Color);
        renderer.DrawText(3, 5, $"HP : {p.Hp} / {p.MaxHp}", ConsoleColor.White);
        renderer.DrawText(3, 6, $"ATK: {p.Attack} (적중시 x2)", ConsoleColor.Cyan);

        // 우측 적 상태
        renderer.DrawText(24, 4, $"[{_enemyInfo.DisplayName}]", _enemyInfo.Color);
        renderer.DrawText(24, 5, $"HP : {_enemyHp} / {_enemyInfo.MaxHp}", ConsoleColor.White);
        renderer.DrawText(24, 6, $"ATK: {_enemyInfo.Attack}", ConsoleColor.Red);

        // 중앙 주사위 표시
        string diceDisplay = _isRolling ? "[ ? ]" : (_lastDiceNumber > 0 ? $"[{_lastDiceNumber:D2}]" : "[--]");
        renderer.DrawText(17, 6, diceDisplay, ConsoleColor.Yellow);

        _playerObj.Render(renderer);
        _diceObj.Render(renderer);
        _enemyObj.Render(renderer);

        // 전투 로그 박스
        for (int x = 1; x < renderer.LogicalWidth - 1; x++)
        {
            renderer.DrawCell(x, 15, "--", ConsoleColor.DarkGray);
            renderer.DrawCell(x, 20, "--", ConsoleColor.DarkGray);
        }

        renderer.DrawText(3, 16, _battleLog, ConsoleColor.Yellow);
        renderer.DrawText(3, 17, _subLog, ConsoleColor.Gray);

        if (!_isRolling)
        {
            renderer.DrawText(3, 19, "선택 입력: [1] 또는 [O] 홀수(ODD)   |   [2] 또는 [E] 짝수(EVEN)", ConsoleColor.Green);
        }
        else
        {
            renderer.DrawText(3, 19, "주사위 판정 중...", ConsoleColor.Cyan);
        }
    }
}
