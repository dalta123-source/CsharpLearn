using System.Diagnostics;

namespace ConsoleOddEvenRpg.Engine;

public static class Time
{
    private static readonly Stopwatch _stopwatch = Stopwatch.StartNew();
    private static double _lastSeconds = 0.0;

    public static float DeltaTime { get; private set; }
    public static float TotalTime { get; private set; }

    public static void Update()
    {
        double current = _stopwatch.Elapsed.TotalSeconds;
        DeltaTime = (float)(current - _lastSeconds);
        if (DeltaTime > 0.1f) DeltaTime = 0.1f;
        TotalTime = (float)current;
        _lastSeconds = current;
    }
}
