namespace Homework;

public enum GameState { Ready, Running, Paused, GameOver }

public sealed class Bird
{
    public float Y { get; set; } = 220;
    public float Velocity { get; set; }
    public RectangleF Bounds => new(150, Y, 34, 28);
}

public sealed class Obstacle
{
    public float X { get; set; }
    public float GapTop { get; set; }
    public bool Scored { get; set; }
    public const float Width = 76;
    public const float Gap = 175;
    public RectangleF Top => new(X, 0, Width, GapTop);
    public RectangleF Bottom => new(X, GapTop + Gap, Width, GameEngine.Ground - GapTop - Gap);
}

public sealed class GameEngine
{
    public const int WorldWidth = 1000;
    public const int Ground = 460;
    private readonly Random random = new(219);
    public Bird Player { get; private set; } = new();
    public List<Obstacle> Obstacles { get; } = [];
    public GameState State { get; private set; } = GameState.Ready;
    public int Score { get; private set; }
    public float Speed => 205 + Math.Min(Score * 5, 100);
    public GameEngine() => Reset();
    public void Reset()
    {
        Player = new Bird();
        Score = 0;
        State = GameState.Ready;
        Obstacles.Clear();
        for (int i = 0; i < 3; i++) Obstacles.Add(new Obstacle { X = 650 + i * 350, GapTop = random.Next(80, 220) });
    }
    public void Flap()
    {
        if (State == GameState.Ready) State = GameState.Running;
        if (State == GameState.Running) Player.Velocity = -345;
    }
    public void Pause()
    {
        if (State == GameState.Running) State = GameState.Paused;
        else if (State == GameState.Paused) State = GameState.Running;
    }
    public void Tick(float seconds)
    {
        if (State != GameState.Running) return;
        float dt = Math.Clamp(seconds, 0, 0.04f);
        Player.Velocity += 1000 * dt;
        Player.Y += Player.Velocity * dt;
        if (Player.Y < 0) { Player.Y = 0; Player.Velocity = 0; }
        foreach (var obstacle in Obstacles)
        {
            obstacle.X -= Speed * dt;
            if (Player.Bounds.IntersectsWith(obstacle.Top) || Player.Bounds.IntersectsWith(obstacle.Bottom)) State = GameState.GameOver;
            if (!obstacle.Scored && obstacle.X + Obstacle.Width < Player.Bounds.Left)
            {
                obstacle.Scored = true;
                Score++;
            }
            if (obstacle.X + Obstacle.Width < 0)
            {
                obstacle.X = Obstacles.Max(x => x.X) + 350;
                obstacle.GapTop = random.Next(80, 220);
                obstacle.Scored = false;
            }
        }
        if (Player.Bounds.Bottom >= Ground) { Player.Y = Ground - Player.Bounds.Height; State = GameState.GameOver; }
    }
}
