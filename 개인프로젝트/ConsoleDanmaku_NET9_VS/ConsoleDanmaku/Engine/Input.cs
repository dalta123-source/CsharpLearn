using System.Runtime.InteropServices;

namespace ConsoleDanmaku.Engine;

public enum KeyCode
{
    Left = 0x25,
    Up = 0x26,
    Right = 0x27,
    Down = 0x28,
    Z = 0x5A,
    X = 0x58,
    Enter = 0x0D,
    Escape = 0x1B
}

public static class Input
{
    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    private static readonly Dictionary<KeyCode, bool> _prev = new();
    private static readonly Dictionary<KeyCode, bool> _curr = new();

    static Input()
    {
        foreach (KeyCode k in Enum.GetValues<KeyCode>())
        {
            _prev[k] = false;
            _curr[k] = false;
        }
    }

    public static void Update()
    {
        foreach (KeyCode k in Enum.GetValues<KeyCode>())
        {
            _prev[k] = _curr[k];
            _curr[k] = (GetAsyncKeyState((int)k) & 0x8000) != 0;
        }
    }

    public static bool GetKey(KeyCode k) => _curr[k];
    public static bool GetKeyDown(KeyCode k) => _curr[k] && !_prev[k];
    public static bool GetKeyUp(KeyCode k) => !_curr[k] && _prev[k];
}
