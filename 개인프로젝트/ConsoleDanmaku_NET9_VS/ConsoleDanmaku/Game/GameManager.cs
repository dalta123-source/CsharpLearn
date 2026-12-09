using ConsoleDanmaku.Engine;

namespace ConsoleDanmaku.Game;

public class GameManager
{
    private readonly DoubleBuffer _buf;
    private readonly int _w = 50; // 논리 가로 50 (콘솔 가로 100칸 = 비율 2:1 보정)
    private readonly int _h = 34; // 논리 세로 34

    private GameState _state = GameState.Title;
    private int _menuIndex;

    private CharacterType _selectedChar = CharacterType.Miko;
    private Difficulty _selectedDiff = Difficulty.Normal;
    private ViewMode _viewMode = ViewMode.TopView;

    private float _px, _py;
    private int _hp, _maxHp, _bombs, _score;
    private float _invincibleTimer;
    private float _fireCooldown;
    private float _ultFlashTimer;
    private SpriteAnimator _playerSprite = null!;
    private BoxCollider _playerCollider = null!;

    private int _stage = 1;
    private bool _isBossPhase;
    private float _stageTimer;
    private float _spawnTimer;

    // 1분(60초) 주기 시점 전환 & 5초 낫 회전 연출
    private float _viewCycleTimer;
    private const float ViewSwitchInterval = 60f;
    private const float ScytheWarnDuration = 5f;
    private readonly SpriteAnimator _scytheAnim = SpriteLibrary.CreateRotatingScythe();

    private readonly List<Enemy> _enemies = new();
    private readonly List<Bullet> _bullets = new();
    private readonly List<Particle> _particles = new();
    private readonly List<HealItem> _healItems = new();
    private readonly Random _rng = new();

    private static readonly string[] BossNames =
    {
        "1보스: 듀라한 (목 없는 기사)",
        "2보스: 바바야가 (숲의 마녀)",
        "3보스: 발푸르기스의 마녀들",
        "4보스: 강림 (타락한 천사)",
        "5보스: 그림 리퍼 (사신)"
    };

    public GameManager()
    {
        _buf = new DoubleBuffer(_w, _h);
    }

    public void Run()
    {
        Time.Init();
        while (true)
        {
            Time.Update();
            Input.Update();

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_state == GameState.Title) break;
                _state = GameState.Title;
                _menuIndex = 0;
            }

            Update(Time.DeltaTime);
            Draw(Time.DeltaTime);
            Thread.Sleep(16);
        }
    }

    private void StartNewGame()
    {
        _stage = 1;
        _score = 0;
        _viewMode = ViewMode.TopView;
        _viewCycleTimer = 0f;
        _maxHp = _selectedDiff switch
        {
            Difficulty.Easy => 150,
            Difficulty.Normal => 100,
            Difficulty.Hard => 80,
            _ => 50
        };
        _hp = _maxHp;
        _bombs = 3;
        _px = _w / 2f - 1;
        _py = _h - 5;
        _playerSprite = SpriteLibrary.CreatePlayer(_selectedChar);
        _playerCollider = new BoxCollider(_playerSprite.CurrentFrame.Width, _playerSprite.CurrentFrame.Height);
        StartStage(_stage);
        _state = GameState.Playing;
    }

    private void StartStage(int stage)
    {
        _isBossPhase = false;
        _stageTimer = 0f;
        _spawnTimer = 0f;
        _enemies.Clear();
        _bullets.Clear();
        _healItems.Clear();
    }

    private void SpawnBoss(int stage)
    {
        _isBossPhase = true;
        _enemies.Clear();
        float diffMult = _selectedDiff switch
        {
            Difficulty.Easy => 0.8f,
            Difficulty.Normal => 1.0f,
            Difficulty.Hard => 1.4f,
            _ => 1.9f
        };
        int bossHp = (int)((450 + stage * 220) * diffMult);
        var sprite = SpriteLibrary.CreateBoss(stage);
        _enemies.Add(new Enemy(_w / 2f - 2, 4f, bossHp, true, sprite, BossNames[stage - 1]));
        _buf.ShakeTimer = 0.4f;
        _buf.ShakeIntensity = 2f;
    }

    private void Update(float dt)
    {
        switch (_state)
        {
            case GameState.Title:
                if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Enter))
                {
                    _menuIndex = 0;
                    _state = GameState.CharacterSelect;
                }
                break;

            case GameState.CharacterSelect:
                if (Input.GetKeyDown(KeyCode.Left) || Input.GetKeyDown(KeyCode.Up))
                    _menuIndex = (_menuIndex + 2) % 3;
                if (Input.GetKeyDown(KeyCode.Right) || Input.GetKeyDown(KeyCode.Down))
                    _menuIndex = (_menuIndex + 1) % 3;
                if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Enter))
                {
                    _selectedChar = (CharacterType)_menuIndex;
                    _menuIndex = 1;
                    _state = GameState.DifficultySelect;
                }
                break;

            case GameState.DifficultySelect:
                if (Input.GetKeyDown(KeyCode.Up) || Input.GetKeyDown(KeyCode.Left))
                    _menuIndex = (_menuIndex + 3) % 4;
                if (Input.GetKeyDown(KeyCode.Down) || Input.GetKeyDown(KeyCode.Right))
                    _menuIndex = (_menuIndex + 1) % 4;
                if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Enter))
                {
                    _selectedDiff = (Difficulty)_menuIndex;
                    StartNewGame();
                }
                break;

            case GameState.Playing:
                UpdatePlaying(dt);
                break;

            case GameState.Result:
                if (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.Enter))
                {
                    _state = GameState.Title;
                }
                break;
        }
    }

    private void UpdatePlaying(float dt)
    {
        if (dt <= 0f) return;

        // 1분(60초) 주기 시점 전환 로직 + 5초 전 낫 회전 경고
        _viewCycleTimer += dt;
        if (_viewCycleTimer >= ViewSwitchInterval - ScytheWarnDuration)
        {
            _scytheAnim.Update(dt);
        }
        if (_viewCycleTimer >= ViewSwitchInterval)
        {
            _viewCycleTimer = 0f;
            _viewMode = _viewMode == ViewMode.TopView ? ViewMode.BackView : ViewMode.TopView;
            _buf.ShakeTimer = 0.5f;
            _buf.ShakeIntensity = 2.5f;
            SpawnExplosion(_w / 2f, _h / 2f, ConsoleColor.Red, 25);
        }

        // 플레이어 이동 (콘솔 2:1 비율 보정에 따라 좌우/상하 체감 속도 균형 맞춤)
        float speed = _selectedChar == CharacterType.Miko ? 24f : (_selectedChar == CharacterType.Priest ? 21f : 19f);
        if (Input.GetKey(KeyCode.Left)) _px -= speed * dt;
        if (Input.GetKey(KeyCode.Right)) _px += speed * dt;
        if (_viewMode == ViewMode.TopView)
        {
            if (Input.GetKey(KeyCode.Up)) _py -= speed * 0.85f * dt;
            if (Input.GetKey(KeyCode.Down)) _py += speed * 0.85f * dt;
            _py = Math.Clamp(_py, 2f, _h - 4f);
        }
        else
        {
            if (Input.GetKey(KeyCode.Up)) _py -= speed * 0.35f * dt;
            if (Input.GetKey(KeyCode.Down)) _py += speed * 0.35f * dt;
            _py = Math.Clamp(_py, _h - 8f, _h - 4f);
        }
        _px = Math.Clamp(_px, 1f, _w - 4f);

        _playerSprite.Update(dt);
        _playerCollider.SyncWithSprite(_px, _py, _playerSprite.CurrentFrame);

        if (_invincibleTimer > 0f) _invincibleTimer -= dt;
        if (_ultFlashTimer > 0f) _ultFlashTimer -= dt;

        // Z키: 연사 & 단발
        _fireCooldown -= dt;
        if ((Input.GetKey(KeyCode.Z) || Input.GetKeyDown(KeyCode.Z)) && _fireCooldown <= 0f)
        {
            FirePlayerWeapon();
            _fireCooldown = _selectedChar == CharacterType.Priest ? 0.11f : 0.14f;
        }

        // X키: 필살기
        if (Input.GetKeyDown(KeyCode.X) && _bombs > 0)
        {
            UseUltimate();
        }

        // 스테이지 진행 (일반 웨이브 18초 후 보스 등장)
        if (!_isBossPhase)
        {
            _stageTimer += dt;
            _spawnTimer -= dt;
            if (_spawnTimer <= 0f)
            {
                SpawnWaveEnemy();
                _spawnTimer = Math.Max(0.45f, 1.4f - _stage * 0.15f);
            }
            if (_stageTimer >= 18f)
            {
                SpawnBoss(_stage);
            }
        }

        // 적 업데이트 & 탄막 발사
        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            var e = _enemies[i];
            e.Update(dt, _viewMode, _w, _h, Time.TotalTime);
            e.ShootTimer -= dt;
            if (e.ShootTimer <= 0f && e.Active)
            {
                FireEnemyDanmaku(e);
            }
            if (!e.Active)
            {
                if (e.Hp <= 0)
                {
                    _score += e.IsBoss ? 10000 * _stage : 350 * _stage;
                    SpawnExplosion(e.X + 1, e.Y + 1, e.IsBoss ? ConsoleColor.Yellow : ConsoleColor.Green, e.IsBoss ? 30 : 10);
                    TrySpawnHealItem(e.X + 1, e.Y + 1, e.Z);

                    if (e.IsBoss)
                    {
                        Time.HitStopTimer = 0.12f;
                        _buf.ShakeTimer = 0.6f;
                        _buf.ShakeIntensity = 3f;
                        if (_stage < 5)
                        {
                            _stage++;
                            StartStage(_stage);
                            return;
                        }
                        else
                        {
                            ScoreManager.AddRecord(_selectedChar, _selectedDiff, _score);
                            _state = GameState.Result;
                            return;
                        }
                    }
                }
                _enemies.RemoveAt(i);
            }
        }

        // 회복 아이템 업데이트 & 획득 검사
        for (int i = _healItems.Count - 1; i >= 0; i--)
        {
            var item = _healItems[i];
            item.Update(dt, _viewMode, _w, _h);
            if (!item.Active)
            {
                _healItems.RemoveAt(i);
                continue;
            }

            if (item.Collider.Intersects(_playerCollider))
            {
                _hp = Math.Min(_maxHp, _hp + item.HealAmount);
                _score += 100;
                SpawnExplosion(item.X, item.Y, ConsoleColor.Green, 6);
                _healItems.RemoveAt(i);
            }
        }

        // 탄막 업데이트 & 충돌 검사
        for (int i = _bullets.Count - 1; i >= 0; i--)
        {
            var b = _bullets[i];
            b.Update(dt, _viewMode, _w, _h);
            if (!b.Active)
            {
                _bullets.RemoveAt(i);
                continue;
            }

            if (b.IsPlayerBullet)
            {
                foreach (var e in _enemies)
                {
                    if (e.Active && b.Collider.Intersects(e.Collider))
                    {
                        e.Hp -= b.Damage;
                        e.FlashTimer = 0.06f;
                        b.Active = false;
                        _score += 25;
                        SpawnExplosion(b.X, b.Y, ConsoleColor.Cyan, 2);
                        break;
                    }
                }
            }
            else
            {
                if (_invincibleTimer <= 0f && b.Collider.Intersects(_playerCollider))
                {
                    b.Active = false;
                    DamagePlayer(15);
                }
            }
        }

        // 파티클 업데이트
        for (int i = _particles.Count - 1; i >= 0; i--)
        {
            _particles[i].Update(dt);
            if (_particles[i].Life <= 0f) _particles.RemoveAt(i);
        }
    }

    private void TrySpawnHealItem(float x, float y, float z)
    {
        (double dropChance, int healAmount) = _selectedDiff switch
        {
            Difficulty.Easy => (0.90, 20),
            Difficulty.Normal => (0.50, 15),
            Difficulty.Hard => (0.25, 10),
            _ => (0.10, 5)
        };

        if (_rng.NextDouble() < dropChance)
        {
            _healItems.Add(new HealItem(x, y, z, healAmount));
        }
    }

    private void FirePlayerWeapon()
    {
        float cx = _px + 1f;
        float cy = _py - 1f;
        switch (_selectedChar)
        {
            case CharacterType.Miko:
                _bullets.Add(new Bullet(cx, cy, 0f, -34f, true, ConsoleColor.Red, "🎴"));
                _bullets.Add(new Bullet(cx, cy, -8f, -32f, true, ConsoleColor.Magenta, "🎴"));
                _bullets.Add(new Bullet(cx, cy, 8f, -32f, true, ConsoleColor.Magenta, "🎴"));
                break;

            case CharacterType.Priest:
                _bullets.Add(new Bullet(cx - 0.5f, cy, 0f, -42f, true, ConsoleColor.Cyan, "✝️"));
                _bullets.Add(new Bullet(cx + 0.5f, cy, 0f, -42f, true, ConsoleColor.White, "✨"));
                break;

            case CharacterType.Monk:
                var b1 = new Bullet(cx, cy, -4f, -30f, true, ConsoleColor.Yellow, "🟡") { Damage = 16 };
                var b2 = new Bullet(cx, cy, 4f, -30f, true, ConsoleColor.Yellow, "🟡") { Damage = 16 };
                _bullets.Add(b1);
                _bullets.Add(b2);
                break;
        }
    }

    private void UseUltimate()
    {
        _bombs--;
        _invincibleTimer = 2.0f;
        _ultFlashTimer = 0.35f;
        Time.HitStopTimer = 0.08f;
        _buf.ShakeTimer = 0.5f;
        _buf.ShakeIntensity = 3f;

        int cleared = _bullets.RemoveAll(b => !b.IsPlayerBullet);
        _score += cleared * 50;

        ConsoleColor col = _selectedChar switch
        {
            CharacterType.Miko => ConsoleColor.Red,
            CharacterType.Priest => ConsoleColor.Cyan,
            _ => ConsoleColor.Yellow
        };
        SpawnExplosion(_px + 1, _py, col, 35);

        foreach (var e in _enemies)
        {
            e.Hp -= 180;
            e.FlashTimer = 0.2f;
        }
    }

    private void SpawnWaveEnemy()
    {
        float x = _rng.Next(4, _w - 6);
        float vx = _rng.Next(-8, 9);
        int hp = 25 + _stage * 12;
        var enemy = new Enemy(x, 2f, hp, false, SpriteLibrary.CreateEnemy());
        enemy.Vx = vx;
        enemy.Vy = 5f + _stage * 0.8f;
        _enemies.Add(enemy);
    }

    private void FireEnemyDanmaku(Enemy e)
    {
        float speedMult = _selectedDiff switch
        {
            Difficulty.Easy => 0.75f,
            Difficulty.Normal => 1.0f,
            Difficulty.Hard => 1.3f,
            _ => 1.65f
        };

        if (!e.IsBoss)
        {
            e.ShootTimer = Math.Max(0.7f, 1.8f / speedMult);
            float dx = _px - e.X;
            float dy = _py - e.Y;
            float len = MathF.Max(1f, MathF.Sqrt(dx * dx + dy * dy));
            _bullets.Add(new Bullet(e.X + 1, e.Y + 1, (dx / len) * 14f * speedMult, (dy / len) * 14f * speedMult, false, ConsoleColor.Green, "🟢"));
            return;
        }

        e.ShootTimer = Math.Max(0.28f, (0.65f - _stage * 0.05f) / speedMult);
        float cx = e.X + 2f;
        float cy = e.Y + 2f;
        float t = Time.TotalTime;

        switch (_stage)
        {
            case 1:
                for (int i = -2; i <= 2; i++)
                {
                    float ang = MathF.PI / 2f + i * 0.25f + MathF.Sin(t * 2f) * 0.3f;
                    _bullets.Add(new Bullet(cx, cy, MathF.Cos(ang) * 16f * speedMult, MathF.Sin(ang) * 16f * speedMult, false, ConsoleColor.Cyan, "⚔️"));
                }
                break;

            case 2:
                for (int i = 0; i < 4; i++)
                {
                    float ang = t * 3.5f + i * (MathF.PI / 2f);
                    _bullets.Add(new Bullet(cx, cy, MathF.Cos(ang) * 14f * speedMult, MathF.Sin(ang) * 14f * speedMult, false, ConsoleColor.Magenta, "🔥"));
                }
                break;

            case 3:
                for (int i = -3; i <= 3; i++)
                {
                    float vx = i * 5f * speedMult;
                    _bullets.Add(new Bullet(cx + i, cy, vx, 15f * speedMult, false, ConsoleColor.Yellow, "⚙️"));
                }
                break;

            case 4:
                int count = 10;
                for (int i = 0; i < count; i++)
                {
                    float ang = (MathF.PI * 2f / count) * i + t;
                    _bullets.Add(new Bullet(cx, cy, MathF.Cos(ang) * 15f * speedMult, MathF.Sin(ang) * 15f * speedMult, false, ConsoleColor.White, "💠"));
                }
                break;

            case 5:
                for (int i = -3; i <= 3; i++)
                {
                    float ang = MathF.PI / 2f + MathF.Sin(t * 4f) * 0.6f + i * 0.18f;
                    _bullets.Add(new Bullet(cx, cy, MathF.Cos(ang) * 18f * speedMult, MathF.Sin(ang) * 18f * speedMult, false, ConsoleColor.Red, "💀"));
                }
                break;
        }
    }

    private void DamagePlayer(int dmg)
    {
        _hp -= dmg;
        _invincibleTimer = 1.2f;
        Time.HitStopTimer = 0.06f;
        _buf.ShakeTimer = 0.35f;
        _buf.ShakeIntensity = 2.5f;
        SpawnExplosion(_px + 1, _py + 1, ConsoleColor.Red, 15);

        if (_hp <= 0)
        {
            _hp = 0;
            ScoreManager.AddRecord(_selectedChar, _selectedDiff, _score);
            _state = GameState.Result;
        }
    }

    private void SpawnExplosion(float x, float y, ConsoleColor col, int count)
    {
        string[] glyphs = { "✨", "💥", "🔸", "⚡" };
        for (int i = 0; i < count; i++)
        {
            float ang = (float)(_rng.NextDouble() * Math.PI * 2);
            float spd = (float)(_rng.NextDouble() * 18 + 4);
            _particles.Add(new Particle(x, y, MathF.Cos(ang) * spd, MathF.Sin(ang) * spd, 0.35f, glyphs[i % glyphs.Length], col));
        }
    }

    private void Draw(float dt)
    {
        _buf.ClearBackBuffer();

        switch (_state)
        {
            case GameState.Title:
                DrawTitle();
                break;
            case GameState.CharacterSelect:
                DrawCharacterSelect();
                break;
            case GameState.DifficultySelect:
                DrawDifficultySelect();
                break;
            case GameState.Playing:
                DrawPlaying();
                break;
            case GameState.Result:
                DrawResult();
                break;
        }

        _buf.Render(dt);
    }

    private void DrawTitle()
    {
        _buf.DrawText(10, 6, "======================================", ConsoleColor.DarkRed);
        _buf.DrawText(12, 8, "🌙 퇴마 탄막 슈팅 : 사신의 낫 🌙", ConsoleColor.Red);
        _buf.DrawText(10, 10, "======================================", ConsoleColor.DarkRed);

        _buf.DrawText(13, 14, "▶ [Z] 또는 [Enter] 로 게임 시작", ConsoleColor.Yellow);
        _buf.DrawText(13, 16, "▶ [ESC] 종료", ConsoleColor.Gray);

        _buf.DrawText(10, 21, "[조작법]", ConsoleColor.Cyan);
        _buf.DrawText(10, 23, "이동: 방향키 (↑↓←→)", ConsoleColor.White);
        _buf.DrawText(10, 24, "탄막 발사: Z 키 / 필살기: X 키", ConsoleColor.White);
        _buf.DrawText(10, 26, "특수 규칙: 1분마다 탑뷰 <-> 백뷰 전환!", ConsoleColor.Magenta);
        _buf.DrawText(10, 27, "전환 5초 전 거대한 낫이 회전합니다.", ConsoleColor.DarkYellow);
    }

    private void DrawCharacterSelect()
    {
        _buf.DrawText(14, 4, "=== 퇴마사 캐릭터 선택 ===", ConsoleColor.Cyan);
        string[] names = { "1. 무녀 (부적 3방향 확산 / 빠른 이동)", "2. 신부 (성광 고속 연사 / 균형형)", "3. 스님 (염주 고화력 파동 / 중화력)" };
        CharacterType[] types = { CharacterType.Miko, CharacterType.Priest, CharacterType.Monk };

        for (int i = 0; i < 3; i++)
        {
            bool sel = _menuIndex == i;
            _buf.DrawText(8, 9 + i * 6, (sel ? "▶ " : "  ") + names[i], sel ? ConsoleColor.Yellow : ConsoleColor.Gray);
            var preview = SpriteLibrary.CreatePlayer(types[i]);
            preview.Draw(_buf, 12, 11 + i * 6);
        }
        _buf.DrawText(12, 29, "[방향키] 선택   [Z/Enter] 결정", ConsoleColor.White);
    }

    private void DrawDifficultySelect()
    {
        _buf.DrawText(15, 5, "=== 난이도 선택 ===", ConsoleColor.Yellow);
        string[] diffs = { "쉬움 (여유로운 탄막 & 높은 체력)", "보통 (표준 퇴마 의식)", "어려움 (빠른 탄속 & 촘촘한 탄막)", "매우 어려움 (극한의 지옥 탄막)" };
        ConsoleColor[] cols = { ConsoleColor.Green, ConsoleColor.Cyan, ConsoleColor.Magenta, ConsoleColor.Red };

        for (int i = 0; i < 4; i++)
        {
            bool sel = _menuIndex == i;
            _buf.DrawText(10, 10 + i * 3, (sel ? "▶ " : "  ") + diffs[i], sel ? cols[i] : ConsoleColor.DarkGray);
        }
        _buf.DrawText(12, 26, "[방향키] 선택   [Z/Enter] 출격!", ConsoleColor.White);
    }

    private void DrawPlaying()
    {
        if (_viewMode == ViewMode.BackView)
        {
            for (int y = 6; y < _h - 2; y += 3)
            {
                for (int x = 1; x < _w - 1; x += 2)
                    _buf.DrawCell(x, y, "··", ConsoleColor.DarkBlue);
            }
            _buf.DrawText(18, 5, "=== 소실점 지평선 ===", ConsoleColor.DarkCyan);
        }

        if (_ultFlashTimer > 0f)
        {
            for (int x = 1; x < _w - 1; x += 4)
                _buf.DrawCell(x, _rng.Next(2, _h - 2), "⚡", ConsoleColor.White);
        }

        float remainSwitch = ViewSwitchInterval - _viewCycleTimer;
        if (remainSwitch <= ScytheWarnDuration)
        {
            _scytheAnim.Draw(_buf, _w / 2 - 1, _h / 2 - 2);
            _buf.DrawText(_w / 2 - 8, _h / 2 + 2, $"⚠️ 시점 전환 임박! {remainSwitch:F1}초", ConsoleColor.Red);
        }

        foreach (var p in _particles)
            _buf.DrawCell((int)p.X, (int)p.Y, p.Glyph, p.Color);

        foreach (var item in _healItems)
            item.Sprite.Draw(_buf, (int)item.X, (int)item.Y);

        foreach (var e in _enemies)
        {
            ConsoleColor? flash = e.FlashTimer > 0f ? ConsoleColor.White : null;
            e.Sprite.Draw(_buf, (int)e.X, (int)e.Y, flash);
        }

        foreach (var b in _bullets)
            b.Sprite.Draw(_buf, (int)b.X, (int)b.Y);

        if (_invincibleTimer <= 0f || ((int)(_invincibleTimer * 20) % 2 == 0))
        {
            _playerSprite.Draw(_buf, (int)_px, (int)_py);
        }

        string viewStr = _viewMode == ViewMode.TopView ? "탑뷰(TOP)" : "백뷰(BACK)";
        _buf.DrawText(1, 0, $"STAGE {_stage}/5 | 시점:{viewStr} ({remainSwitch:F0}s) | SCORE:{_score}", ConsoleColor.White);
        _buf.DrawText(1, _h - 1, $"HP:{_hp}/{_maxHp} | 필살기(X):{_bombs}개 | 발사(Z)", ConsoleColor.Green);

        var boss = _enemies.FirstOrDefault(e => e.IsBoss);
        if (boss != null)
        {
            _buf.DrawText(1, 1, boss.Name, ConsoleColor.Red);
            int barWidth = 30;
            int filled = (int)Math.Clamp((float)boss.Hp / boss.MaxHp * barWidth, 0, barWidth);
            string bar = new string('█', filled) + new string('░', barWidth - filled);
            _buf.DrawText(1, 2, bar, ConsoleColor.Yellow);
        }
    }

    private void DrawResult()
    {
        bool cleared = _hp > 0 && _stage == 5;
        _buf.DrawText(14, 4, cleared ? "🎉 모든 보스 퇴마 완료! 🎉" : "💀 퇴마 실패... 영혼이 잠식되었습니다 💀", cleared ? ConsoleColor.Yellow : ConsoleColor.Red);

        int rank = ScoreManager.GetRankOfScore(_score);
        _buf.DrawText(15, 7, $"최종 점수: {_score} 점 (현재 {rank}위)", ConsoleColor.Cyan);

        _buf.DrawText(12, 11, "=== 명예의 전당 (TOP 5) ===", ConsoleColor.White);
        var top = ScoreManager.GetTopRanks(5);
        for (int i = 0; i < top.Count; i++)
        {
            var r = top[i];
            _buf.DrawText(10, 13 + i * 2, $"{i + 1}위 | {r.CharacterName} | {r.DifficultyName} | {r.Score}점", i == rank - 1 ? ConsoleColor.Yellow : ConsoleColor.Gray);
        }

        _buf.DrawText(12, 26, "▶ [Z] 또는 [Enter] 를 눌러 타이틀로 복귀", ConsoleColor.Green);
    }
}
