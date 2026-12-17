namespace FlappyBird;
using Spectre.Console;
using Spectre.Console.Rendering;

public class Game
{
    public delegate void GameEventHandler(Game sender);
    public event GameEventHandler? Tick;
    public event GameEventHandler? FlapPressed;
    public event GameEventHandler? Restarted;

    public Func<string> GameOverDetails { get; set; } = () => "";
    public Func<IRenderable>? Footer { get; set; }

    private IRenderable Compose(IRenderable main) =>
        Footer is null ? main : new Rows(main, Footer());
    private bool _isGameOver;
    public void EndRound() => _isGameOver = true;
    
    private readonly List<IDrawable> _drawables = new();
    private bool _running;
    private readonly GameScreen _screen;
    
    public int Width { get; }
    public int Height { get; }

    public Game(int width, int height)
    {
        Width = width;
        Height = height;
        _screen = new GameScreen(width, height);
    }
    
    public void AddDrawable(IDrawable drawable) => _drawables.Add(drawable);
    
    public void Run()
    {
        _running = true;
        AnsiConsole.Clear();

        AnsiConsole.Live(ScreenRenderer.ToPanel(_screen)).Start(ctx =>
        {
            while (_running)
            {
                HandleInput();

                if (_isGameOver)
                {
                    ctx.UpdateTarget(Compose(ScreenRenderer.ToGameOverPanel(Width, Height, GameOverDetails())));
                }
                else
                {
                    Tick?.Invoke(this);
                    Draw();
                    ctx.UpdateTarget(Compose(ScreenRenderer.ToPanel(_screen)));
                }

                ctx.Refresh();
                Thread.Sleep(80);
            }
        });
    }

    private void HandleInput()
    {
        while (Console.KeyAvailable)
        {
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.Escape:
                    _running = false;
                    break;
                case ConsoleKey.Spacebar when !_isGameOver:
                    FlapPressed?.Invoke(this);
                    break;
                case ConsoleKey.R when _isGameOver:
                    Restart();
                    break;
            }
        }
    }

    private void Draw()
    {
        _screen.Clear();

        foreach (var drawable in _drawables)
        {
            drawable.Draw(_screen);
        }
    }
    
    public void Stop() => _running = false;
    
    private void Restart()
    {
        _isGameOver = false;
        Restarted?.Invoke(this);
    }
}