using Spectre.Console;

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
    }

    private void OnPipePassed(Pipe pipe)
    {
        Score += 1;
        if (Score > BestScore)
            BestScore = Score;
    }

    private void OnRestarted(Game sender)
    {
        Score = 0;
    }

    public void Draw(GameScreen screen)
    {
        const int inner = 16;

        string[] lines =
        {
            $"Score: {Score}",
            $"Best score: {BestScore}"
        };

        var box = new string[lines.Length + 2];
        box[0] = "┌" + new string('─', inner) + "┐";
        for (int i = 0; i < lines.Length; i++)
            box[i + 1] = "│ " + lines[i].PadRight(inner - 1) + "│";
        box[box.Length - 1] = "└" + new string('─', inner) + "┘";

        var origin = new Position(screen.Width - inner - 3, 0);
        screen.DrawSprite(origin, box, Color.White, solid: true);
    }

    public void Dispose()
    {
        _pipes.PipePassed -= OnPipePassed;
        _game.Restarted -= OnRestarted;
    }
}