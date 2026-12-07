namespace ConsoleOddEvenRpg.Engine;

public static class SceneManager
{
    public static Scene? CurrentScene { get; private set; }

    public static void ChangeScene(Scene nextScene)
    {
        CurrentScene?.OnExit();
        CurrentScene = nextScene;
        CurrentScene.OnEnter();
    }
}
