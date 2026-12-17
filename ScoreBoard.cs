using Spectre.Console;
using System.Text.Json;

namespace FlappyBird;

public class ScoreBoard : IDrawable, IDisposable
{
    private const string SaveFile = "best_score.json";

    private readonly Game _game;
    private readonly PipeManager _pipes;

    public Score Current { get; private set; }
    public Score BestScore { get; private set; }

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
        Current += 1;
        if (Current > BestScore)
        {
            BestScore = Current;
            SaveBestScore();
        }
    }

    private void OnRestarted(Game sender)
    {
        Current = new Score(0);
    }

    private static string Row(string label, Score value, int width)
    {
        var number = value.ToString();
        return label + number.PadLeft(width - label.Length);
    }

    public void Draw(GameScreen screen)
    {
        const int inner = 16;
        const int contentWidth = inner - 2;

        bool isRecord = Current == BestScore && Current > new Score(0);

        string[] lines =
        {
            Row("Score:", Current, contentWidth),
            Row("Best score:", BestScore, contentWidth),
            (isRecord ? "NEW RECORD!" : "").PadRight(contentWidth)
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
        var json = new { BestScore = BestScore.Value };
        File.WriteAllText(SaveFile, JsonSerializer.Serialize(json));
    }

    public void LoadBestScore()
    {
        if (!File.Exists(SaveFile))
            return;

        try
        {
            var json = File.ReadAllText(SaveFile);
            using var doc = JsonDocument.Parse(json);
            BestScore = new Score(doc.RootElement.GetProperty("BestScore").GetInt32());
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or IOException)
        {
            BestScore = new Score(0);
        }
    }

    public void Dispose()
    {
        _pipes.PipePassed -= OnPipePassed;
        _game.Restarted -= OnRestarted;
    }
}