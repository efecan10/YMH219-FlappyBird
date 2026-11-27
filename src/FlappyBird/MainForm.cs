using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace Homework;

public sealed class GameCanvas : Control
{
    public GameEngine Game { get; }
    public GameCanvas(GameEngine game) { Game = game; DoubleBuffered = true; Dock = DockStyle.Fill; }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.ScaleTransform(Width / 1000f, Height / 510f);
        using var sky = new LinearGradientBrush(new Rectangle(0, 0, 1000, 510), Color.FromArgb(24, 49, 77), Color.FromArgb(47, 88, 112), 90);
        g.FillRectangle(sky, 0, 0, 1000, 510);
        using var cloud = new SolidBrush(Color.FromArgb(24, 255, 255, 255));
        for (int i = 0; i < 6; i++) { g.FillEllipse(cloud, i * 210 - 40, 75 + i % 2 * 75, 180, 40); }
        using var distant = new SolidBrush(Color.FromArgb(22, 46, 65));
        for (int i = 0; i < 15; i++) g.FillRectangle(distant, i * 75, 320 + i % 3 * 25, 55, 150);
        using var pipe = new SolidBrush(Ui.Accent);
        using var rim = new SolidBrush(Color.FromArgb(31, 166, 139));
        foreach (var obstacle in Game.Obstacles)
        {
            g.FillRectangle(pipe, obstacle.Top);
            g.FillRectangle(pipe, obstacle.Bottom);
            g.FillRectangle(rim, obstacle.X - 5, obstacle.GapTop - 20, Obstacle.Width + 10, 20);
            g.FillRectangle(rim, obstacle.X - 5, obstacle.GapTop + Obstacle.Gap, Obstacle.Width + 10, 20);
        }
        using var ground = new SolidBrush(Color.FromArgb(17, 33, 48));
        g.FillRectangle(ground, 0, GameEngine.Ground, 1000, 50);
        g.FillRectangle(pipe, 0, GameEngine.Ground, 1000, 3);
        var bird = Game.Player.Bounds;
        using var yellow = new SolidBrush(Color.FromArgb(255, 207, 83));
        g.FillEllipse(yellow, bird);
        g.FillEllipse(Brushes.White, bird.X + 20, bird.Y + 4, 10, 10);
        g.FillEllipse(Brushes.Black, bird.X + 25, bird.Y + 7, 4, 4);
        g.FillPolygon(Brushes.Orange, [new PointF(bird.Right - 2, bird.Y + 13), new PointF(bird.Right + 10, bird.Y + 17), new PointF(bird.Right - 2, bird.Y + 20)]);
        using var scoreFont = new Font("Segoe UI Semibold", 32);
        g.DrawString(Game.Score.ToString("D2"), scoreFont, Brushes.White, 25, 18);
        if (Game.State != GameState.Running)
        {
            using var overlay = new SolidBrush(Color.FromArgb(205, 14, 23, 38));
            g.FillRectangle(overlay, 285, 155, 460, 150);
            using var big = new Font("Segoe UI Semibold", 25);
            using var small = new Font("Segoe UI", 12);
            string title = Game.State switch { GameState.Ready => "Uçuşa hazır mısın?", GameState.Paused => "Oyun duraklatıldı", _ => "GAME OVER" };
            string hint = Game.State switch { GameState.Ready => "SPACE ile başla ve yüksel", GameState.Paused => "P ile devam et", _ => "R ile yeni oyun başlat" };
            g.DrawString(title, big, Brushes.White, 320, 180);
            g.DrawString(hint, small, pipe, 325, 240);
        }
    }
}

public sealed class MainForm : StudioForm
{
    private readonly GameEngine game = new();
    private readonly GameCanvas canvas;
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 16 };
    private readonly Stopwatch clock = new();
    private readonly Label stats = Ui.Label("SKOR  00", 320);
    private readonly string recordPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219", "flappy-record.txt");
    private int best;
    private bool spaceHeld;
    private bool capturing;
    public MainForm() : base("Flappy Bird", "Ritmi yakala. Engelleri aş. Kendi rekorunu kır.", "01")
    {
        KeyPreview = true;
        canvas = new GameCanvas(game);
        Body.Controls.Add(canvas);
        Body.Controls.Add(Ui.Bar(Ui.Button("Yeni oyun · R", (_, _) => ResetGame(), true), Ui.Button("Duraklat · P", (_, _) => { game.Pause(); canvas.Invalidate(); }), stats));
        try { if (File.Exists(recordPath)) int.TryParse(File.ReadAllText(recordPath), out best); } catch (IOException) { }
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Space) { if (!spaceHeld) game.Flap(); spaceHeld = true; e.Handled = true; e.SuppressKeyPress = true; }
            if (e.KeyCode == Keys.R) ResetGame();
            if (e.KeyCode == Keys.P) game.Pause();
        };
        KeyUp += (_, e) => { if (e.KeyCode == Keys.Space) spaceHeld = false; };
        Deactivate += (_, _) => { spaceHeld = false; if (game.State == GameState.Running) game.Pause(); };
        timer.Tick += (_, _) =>
        {
            float dt = (float)clock.Elapsed.TotalSeconds;
            clock.Restart();
            game.Tick(dt);
            if (!capturing && game.Score > best)
            {
                best = game.Score;
                try { Directory.CreateDirectory(Path.GetDirectoryName(recordPath)!); File.WriteAllText(recordPath, best.ToString()); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Report("Rekor kaydedilemedi: " + ex.Message); }
            }
            stats.Text = $"SKOR  {game.Score:D2}     REKOR  {best:D2}     HIZ  {game.Speed:0}";
            canvas.Invalidate();
        };
        clock.Start(); timer.Start();
        Report("SPACE: yüksel     P: duraklat / devam et     R: yeniden başlat");
    }
    private void ResetGame() { game.Reset(); clock.Restart(); canvas.Invalidate(); canvas.Focus(); }
    public override Task PrepareCapture(int step)
    {
        capturing = true; timer.Stop(); game.Reset();
        if (step == 2) { game.Flap(); for (int i = 0; i < 150; i++) game.Tick(.016f); }
        canvas.Invalidate();
        return Task.CompletedTask;
    }
    protected override void Dispose(bool disposing) { if (disposing) timer.Dispose(); base.Dispose(disposing); }
}
