using System.Text;

namespace ConsoleDanmaku.Engine;

public class DoubleBuffer
{
    // 논리 해상도 (1셀 = 가로 2문자, 세로 1문자 비율 보정)
    public int LogicalWidth { get; }
    public int LogicalHeight { get; }
    public int ConsoleWidth => LogicalWidth * 2;
    public int ConsoleHeight => LogicalHeight;

    private readonly string[,] _frontChars;
    private readonly ConsoleColor[,] _frontColors;
    private readonly string[,] _backChars;
    private readonly ConsoleColor[,] _backColors;

    public float ShakeTimer { get; set; }
    public float ShakeIntensity { get; set; }
    private readonly Random _rng = new();

    public DoubleBuffer(int logicalWidth, int logicalHeight)
    {
        LogicalWidth = logicalWidth;
        LogicalHeight = logicalHeight;
        _frontChars = new string[logicalHeight, logicalWidth];
        _frontColors = new ConsoleColor[logicalHeight, logicalWidth];
        _backChars = new string[logicalHeight, logicalWidth];
        _backColors = new ConsoleColor[logicalHeight, logicalWidth];

        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible = false;
        try
        {
            Console.SetWindowSize(Math.Min(ConsoleWidth + 2, Console.LargestWindowWidth), Math.Min(ConsoleHeight + 2, Console.LargestWindowHeight));
            Console.SetBufferSize(Math.Min(ConsoleWidth + 2, Console.LargestWindowWidth), Math.Min(ConsoleHeight + 2, Console.LargestWindowHeight));
        }
        catch { }

        ClearBackBuffer();
        for (int y = 0; y < logicalHeight; y++)
            for (int x = 0; x < logicalWidth; x++)
                _frontChars[y, x] = "";
    }

    public void ClearBackBuffer(string fill = "  ", ConsoleColor color = ConsoleColor.Black)
    {
        for (int y = 0; y < LogicalHeight; y++)
        {
            for (int x = 0; x < LogicalWidth; x++)
            {
                _backChars[y, x] = fill;
                _backColors[y, x] = color;
            }
        }
    }

    public void DrawCell(int lx, int ly, string twoCharCell, ConsoleColor color = ConsoleColor.White)
    {
        if (lx < 0 || lx >= LogicalWidth || ly < 0 || ly >= LogicalHeight) return;
        if (twoCharCell.Length == 1) twoCharCell += " ";
        else if (twoCharCell.Length > 2) twoCharCell = twoCharCell.Substring(0, 2);
        _backChars[ly, lx] = twoCharCell;
        _backColors[ly, lx] = color;
    }

    public void DrawText(int lx, int ly, string text, ConsoleColor color = ConsoleColor.White)
    {
        int cx = lx;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            bool isWide = c >= 0x1100; // 한글/전각 문자 처리
            if (isWide)
            {
                DrawCell(cx, ly, c.ToString(), color);
                cx += 1;
            }
            else
            {
                string pair = c.ToString();
                if (i + 1 < text.Length && text[i + 1] < 0x1100)
                {
                    pair += text[i + 1];
                    i++;
                }
                else
                {
                    pair += " ";
                }
                DrawCell(cx, ly, pair, color);
                cx += 1;
            }
        }
    }

    public void Render(float dt)
    {
        int ox = 0, oy = 0;
        if (ShakeTimer > 0f)
        {
            ShakeTimer -= dt;
            int mag = Math.Max(1, (int)ShakeIntensity);
            ox = _rng.Next(-mag, mag + 1);
            oy = _rng.Next(-mag, mag + 1);
        }

        ConsoleColor currentColor = Console.ForegroundColor;
        for (int y = 0; y < LogicalHeight; y++)
        {
            for (int x = 0; x < LogicalWidth; x++)
            {
                int sx = x - ox;
                int sy = y - oy;
                string ch = (sx >= 0 && sx < LogicalWidth && sy >= 0 && sy < LogicalHeight) ? _backChars[sy, sx] : "  ";
                ConsoleColor col = (sx >= 0 && sx < LogicalWidth && sy >= 0 && sy < LogicalHeight) ? _backColors[sy, sx] : ConsoleColor.Black;

                if (_frontChars[y, x] != ch || _frontColors[y, x] != col)
                {
                    _frontChars[y, x] = ch;
                    _frontColors[y, x] = col;
                    try
                    {
                        Console.SetCursorPosition(x * 2, y);
                        if (currentColor != col)
                        {
                            Console.ForegroundColor = col;
                            currentColor = col;
                        }
                        Console.Write(ch);
                    }
                    catch { }
                }
            }
        }
    }
}
