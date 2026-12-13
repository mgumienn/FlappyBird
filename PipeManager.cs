namespace FlappyBird;

public class PipeManager : IDrawable, IDisposable
{
    private const int SpawnInterval = 40;

    private readonly Game _game;
    private readonly Func<int> _gapTopProvider;
    private readonly int _passLineX;
    private readonly List<Pipe> _pipes = new();
    private int _ticksSinceSpawn = SpawnInterval;

    public event Action<Pipe>? PipePassed;

    public PipeManager(Game game, Func<int> gapTopProvider, int passLineX)
    {
        _game = game;
        _gapTopProvider = gapTopProvider;
        _passLineX = passLineX;
        _game.Tick += OnTick;
        _game.Restarted += OnRestarted;
    }

    private void OnTick(Game sender)
    {
        _ticksSinceSpawn++;
        if (_ticksSinceSpawn >= SpawnInterval)
        {
            var pipe = new Pipe(_game, _game.Width, _gapTopProvider(), _passLineX);
            pipe.Passed += OnPipePassed;
            _pipes.Add(pipe);
            _ticksSinceSpawn = 0;
        }

        _pipes.RemoveAll(pipe =>
        {
            if (pipe.X + Pipe.Width > 0) return false;
            DisposePipe(pipe);
            return true;
        });
    }

    private void OnPipePassed(Pipe pipe) => PipePassed?.Invoke(pipe);

    private void DisposePipe(Pipe pipe)
    {
        pipe.Passed -= OnPipePassed;
        pipe.Dispose();
    }

    public void Draw(GameScreen screen)
    {
        foreach (var pipe in _pipes)
            pipe.Draw(screen);
    }

    public bool Collides(Position position)
    {
        return _pipes.Any(pipe => pipe.Collides(position));
    }

    private void OnRestarted(Game sender)
    {
        foreach (var pipe in _pipes) DisposePipe(pipe);
        _pipes.Clear();
        _ticksSinceSpawn = SpawnInterval;
    }
    
    public void Dispose()
    {
        _game.Tick -= OnTick;
        foreach (var pipe in _pipes) DisposePipe(pipe);
        _game.Restarted -= OnRestarted;
    }
}