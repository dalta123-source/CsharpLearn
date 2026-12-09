using System.Runtime.InteropServices;
using System.Text;

namespace ConsoleDanmaku.Engine;

public class DoubleBuffer
{
    // 논리 해상도 (1논리셀 = 콘솔 가로 2칸, 세로 1줄로 1:1 정사각형 비율 보정)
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

        if (OperatingSystem.IsWindows())
        {
            try
            {
                int winW = Math.Min(ConsoleWidth + 2, Console.LargestWindowWidth);
                int winH = Math.Min(ConsoleHeight + 2, Console.LargestWindowHeight);
                Console.SetWindowSize(winW, winH);
                Console.SetBufferSize(winW, winH);
            }
            catch { }
        }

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

    // 논리 좌표 (lx, ly)에 정확히 가로 2칸 폭(2 컬럼)의 셀을 기록
    public void DrawCell(int lx, int ly, string twoCharCell, ConsoleColor color = ConsoleColor.White)
    {
        if (lx < 0 || lx >= LogicalWidth || ly < 0 || ly >= LogicalHeight) return;

        int displayWidth = GetDisplayWidth(twoCharCell);
        if (displayWidth == 1)
        {
            twoCharCell += " ";
        }
        else if (displayWidth > 2)
        {
            twoCharCell = twoCharCell.Substring(0, 1);
            if (GetDisplayWidth(twoCharCell) == 1) twoCharCell += " ";
        }

        _backChars[ly, lx] = twoCharCell;
        _backColors[ly, lx] = color;
    }

    // 문자열의 전각(한글/이모지: 폭 2)과 반각(영문/숫자/기호: 폭 1)을 계산하여 가로 2칸 셀 단위로 정렬 출력
    public void DrawText(int lx, int ly, string text, ConsoleColor color = ConsoleColor.White)
    {
        int cx = lx;
        var enumerator = System.Globalization.StringInfo.GetTextElementEnumerator(text);
        List<string> elements = new();
        while (enumerator.MoveNext())
        {
            elements.Add(enumerator.GetTextElement());
        }

        for (int i = 0; i < elements.Count; i++)
        {
            string elem = elements[i];
            int w = GetDisplayWidth(elem);
            if (w >= 2)
            {
                DrawCell(cx, ly, elem, color);
                cx += 1;
            }
            else
            {
                string pair = elem;
                if (i + 1 < elements.Count && GetDisplayWidth(elements[i + 1]) == 1)
                {
                    pair += elements[i + 1];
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

    private static int GetDisplayWidth(string s)
    {
        if (string.IsNullOrEmpty(s)) return 0;
        if (s.Length >= 2 && char.IsSurrogatePair(s, 0)) return 2; // 이모지 서로게이트 페어
        char c = s[0];
        // 한글, 한자, 전각 기호, 주요 특수 기호(폭 2) 판별
        if (c >= 0x1100 || (c >= 0x2600 && c <= 0x27BF) || (c >= 0x2B00 && c <= 0x2BFF))
            return 2;
        return 1;
    }

    // 프론트 버퍼와 백 버퍼를 비교해 변경된 셀만 부분 갱신(Dirty-Rect Diff)하여 콘솔 깜빡임 제거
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
        StringBuilder lineBuf = new();

        for (int y = 0; y < LogicalHeight; y++)
        {
            int x = 0;
            while (x < LogicalWidth)
            {
                int sx = x - ox;
                int sy = y - oy;
                bool inBounds = sx >= 0 && sx < LogicalWidth && sy >= 0 && sy < LogicalHeight;
                string ch = inBounds ? _backChars[sy, sx] : "  ";
                ConsoleColor col = inBounds ? _backColors[sy, sx] : ConsoleColor.Black;

                if (_frontChars[y, x] == ch && _frontColors[y, x] == col)
                {
                    x++;
                    continue;
                }

                // 연속된 변경 구간(Span)을 한 번의 Console.Write로 묶어 출력 속도 극대화 및 깜빡임 방지
                int startX = x;
                lineBuf.Clear();
                while (x < LogicalWidth)
                {
                    int csx = x - ox;
                    int csy = y - oy;
                    bool cIn = csx >= 0 && csx < LogicalWidth && csy >= 0 && csy < LogicalHeight;
                    string cch = cIn ? _backChars[csy, csx] : "  ";
                    ConsoleColor ccol = cIn ? _backColors[csy, csx] : ConsoleColor.Black;

                    if ((_frontChars[y, x] == cch && _frontColors[y, x] == ccol) || ccol != col)
                        break;

                    _frontChars[y, x] = cch;
                    _frontColors[y, x] = ccol;
                    lineBuf.Append(cch);
                    x++;
                }

                try
                {
                    Console.SetCursorPosition(startX * 2, y);
                    if (currentColor != col)
                    {
                        Console.ForegroundColor = col;
                        currentColor = col;
                    }
                    Console.Write(lineBuf.ToString());
                }
                catch { }
            }
        }
    }
}
