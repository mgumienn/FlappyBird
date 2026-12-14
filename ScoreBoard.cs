using Spectre.Console;
using System.Text.Json;

namespace FlappyBird;

public class ScoreBoard : IDrawable, IDisposable
{
    private readonly Game _game;
    private readonly PipeManager _pipes;

    public int Score { get; private set; }
    public int BestScore { get; private set; }

    public ScoreBoard(Game game, PipeManager pipes)
    {
        _game = game;
        _pipes = pipes;
        _pipes.PipePassed += OnPipePassed;
        _game.Restarted += OnRestarted;
        LoadBestScore();
    }

    private void OnPipePassed(Pipe pipe)
    {
        Score += 1;
        if (Score > BestScore)
        {
            BestScore = Score;
            SaveBestScore();
        }
    }

    private void OnRestarted(Game sender)
    {
        Score = 0;
    }

    private static string Row(string label, int value, int width)
    {
        var number = value.ToString();
        return label + number.PadLeft(width - label.Length);
    }

    public void Draw(GameScreen screen)
    {
        const int inner = 16;
        const int contentWidth = inner - 2;

        string[] lines =
        {
            Row("Score:", Score, contentWidth),
            Row("Best score:", BestScore, contentWidth)
        };

        var box = new string[lines.Length + 2];
        box[0] = "┌" + new string('─', inner) + "┐";
        for (int i = 0; i < lines.Length; i++)
            box[i + 1] = "│ " + lines[i] + " │";
        box[box.Length - 1] = "└" + new string('─', inner) + "┘";

        var origin = new Position(screen.Width - inner - 3, 0);
        screen.DrawSprite(origin, box, Color.White, solid: true);
    }

    public void SaveBestScore()
    {
        var json = new { BestScore = BestScore };
        File.WriteAllText("best_score.json", JsonSerializer.Serialize(json));
    }

    public void LoadBestScore()
    {
            if (!File.Exists("best_score.json"))
        return;
        var json = File.ReadAllText("best_score.json");
        using var doc = JsonDocument.Parse(json);
        BestScore = doc.RootElement.GetProperty("BestScore").GetInt32();
    }

    public void Dispose()
    {
        _pipes.PipePassed -= OnPipePassed;
        _game.Restarted -= OnRestarted;
    }
}