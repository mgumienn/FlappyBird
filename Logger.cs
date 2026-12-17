using Spectre.Console;
using Spectre.Console.Rendering;

namespace FlappyBird;

public class Logger : IDisposable
{
    private const int MaxMessages = 4;

    private readonly Game _game;
    private readonly Bird _bird;
    private readonly PipeManager _pipes;
    private readonly Queue<string> _messages = new();
    private int _flapCount;

    public Logger(Game game, Bird bird, PipeManager pipes)
    {
        _game = game;
        _bird = bird;
        _pipes = pipes;

        _game.FlapPressed += OnFlapPressed;
        _game.Restarted += OnRestarted;
        _bird.Hit += OnBirdHit;
        _pipes.PipePassed += OnPipePassed;

        Log("Gra rozpoczeta");
    }

    private void Log(string message)
    {
        _messages.Enqueue($"[{DateTime.Now:HH:mm:ss}] {message}");
        while (_messages.Count > MaxMessages)
            _messages.Dequeue();
    }

    private void OnFlapPressed(Game sender)
    {
        _flapCount++;
        Log($"Ptak macha skrzydlami (x{_flapCount})");
    }

    private void OnRestarted(Game sender)
    {
        _flapCount = 0;
        Log("Nowa runda");
    }

    private void OnBirdHit(Bird bird)
    {
        Log($"Ptak uderzyl w przeszkode na pozycji ({bird.Position.X}, {bird.Position.Y})");
    }

    private void OnPipePassed(Pipe pipe)
    {
        Log("Ptak minal rure");
    }

    public IRenderable Render()
    {
        var rows = new List<IRenderable>();
        foreach (var message in _messages)
            rows.Add(new Text(message, new Style(Color.Grey)));
        while (rows.Count < MaxMessages)
            rows.Add(new Text(""));

        return new Panel(new Rows(rows))
        {
            Header = new PanelHeader("Komentator", Justify.Left),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Grey),
            Padding = new Padding(1, 0),
            Width = _game.Width + 2
        };
    }

    public void Dispose()
    {
        _game.FlapPressed -= OnFlapPressed;
        _game.Restarted -= OnRestarted;
        _bird.Hit -= OnBirdHit;
        _pipes.PipePassed -= OnPipePassed;
    }
}