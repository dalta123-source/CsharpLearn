using System.Diagnostics;

namespace ConsoleDanmaku.Engine;

public static class Time
{
    private static readonly Stopwatch _sw = new();
    private static double _lastElapsed;
    public static float DeltaTime { get; private set; }
    public static float TotalTime { get; private set; }
    public static float HitStopTimer { get; set; }

    public static void Init()
    {
        _sw.Restart();
        _lastElapsed = 0;
    }

    public static void Update()
    {
        double now = _sw.Elapsed.TotalSeconds;
        float rawDt = (float)(now - _lastElapsed);
        _lastElapsed = now;
        if (rawDt > 0.05f) rawDt = 0.05f;
        TotalTime += rawDt;

        if (HitStopTimer > 0f)
        {
            HitStopTimer -= rawDt;
            DeltaTime = 0f;
        }
        else
        {
            DeltaTime = rawDt;
        }
    }
}
