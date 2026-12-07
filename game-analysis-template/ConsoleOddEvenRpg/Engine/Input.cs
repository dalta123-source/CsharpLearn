using System.Runtime.InteropServices;

namespace ConsoleOddEvenRpg.Engine;

public static class Input
{
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private static readonly bool[] _prevKeys = new bool[256];
    private static readonly bool[] _currKeys = new bool[256];

    public static void Update()
    {
        if (!OperatingSystem.IsWindows())
        {
            UpdateFallback();
            return;
        }

        for (int i = 0; i < 256; i++)
        {
            _prevKeys[i] = _currKeys[i];
            _currKeys[i] = (GetAsyncKeyState(i) & 0x8000) != 0;
        }
    }

    private static void UpdateFallback()
    {
        Array.Copy(_currKeys, _prevKeys, 256);
        Array.Clear(_currKeys, 0, 256);
        while (Console.KeyAvailable)
        {
            var key = Console.ReadKey(true);
            int code = (int)key.Key;
            if (code is >= 0 and < 256)
            {
                _currKeys[code] = true;
            }
        }
    }

    // 키를 누르는 순간 (1프레임)
    public static bool GetKeyDown(ConsoleKey key)
    {
        int code = (int)key;
        return code is >= 0 and < 256 && _currKeys[code] && !_prevKeys[code];
    }

    // 키를 누르고 있는 동안
    public static bool GetKey(ConsoleKey key)
    {
        int code = (int)key;
        return code is >= 0 and < 256 && _currKeys[code];
    }

    // 키에서 손을 떼는 순간 (1프레임)
    public static bool GetKeyUp(ConsoleKey key)
    {
        int code = (int)key;
        return code is >= 0 and < 256 && !_currKeys[code] && _prevKeys[code];
    }
}
