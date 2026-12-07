using ConsoleOddEvenRpg.Engine;
using ConsoleOddEvenRpg.Scenes;

namespace ConsoleOddEvenRpg;

internal class Program
{
    static void Main()
    {
        // 논리 해상도 38 x 22 (콘솔 실제 출력 폭 76 x 22 -> 2:1 비율 보정으로 정사각형 그리드 구현)
        var renderer = new DoubleBufferRenderer(logicalWidth: 38, logicalHeight: 22);

        SceneManager.ChangeScene(new TitleScene());

        while (true)
        {
            Time.Update();
            Input.Update();

            if (Input.GetKeyDown(ConsoleKey.Escape))
            {
                break;
            }

            var currentScene = SceneManager.CurrentScene;
            if (currentScene != null)
            {
                currentScene.Update();
                renderer.Clear();
                currentScene.Render(renderer);
                renderer.Present();
            }

            Thread.Sleep(16); // 약 60 FPS 프레임 제한
        }

        Console.ResetColor();
        Console.Clear();
    }
}
