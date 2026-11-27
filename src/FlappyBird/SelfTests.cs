namespace Homework;

public static class SelfTests
{
    public const string Summary = "Jump, gravity, ground collision, obstacle collision, score once, recycling, pause and reset.";
    public static Task Run()
    {
        var g = new GameEngine();
        Ui.Require(g.Obstacles.Count >= 2 && g.Score == 0, "Initial state");
        float y = g.Player.Y;
        g.Flap(); g.Tick(.016f);
        Ui.Require(g.Player.Y < y, "Jump");
        g.Pause(); y = g.Player.Y; g.Tick(.04f);
        Ui.Require(g.Player.Y == y, "Pause");
        g.Pause();
        for (int i = 0; i < 150; i++) g.Tick(.016f);
        Ui.Require(g.State == GameState.GameOver, "Ground collision");
        g.Reset(); g.Flap(); g.Obstacles[0].X = 150; g.Obstacles[0].GapTop = 250; g.Tick(.016f);
        Ui.Require(g.State == GameState.GameOver, "Obstacle collision");
        g.Reset(); g.Flap(); g.Obstacles[0].X = 60; g.Tick(.016f); g.Tick(.016f);
        Ui.Require(g.Score == 1, "Single score");
        g.Obstacles[0].X = -100; g.Tick(.016f);
        Ui.Require(g.Obstacles[0].X > 1000 && !g.Obstacles[0].Scored, "Recycle");
        g.Reset(); Ui.Require(g.Score == 0 && g.Player.Velocity == 0 && g.State == GameState.Ready, "Reset");
        return Task.CompletedTask;
    }
}
