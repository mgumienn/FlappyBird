namespace FlappyBird;
using Spectre.Console;

public class Pipe : IDrawable, IDisposable
{
    public const int GapHeight = 7;

    private readonly Game _game;
    private readonly int _gapTop;
    public const int Width = 8;

    public event Action<Pipe>? Passed;

    private readonly int _passLineX;
    private bool _passed;

    private static readonly string[] TopCap    = { "|      |", "|______|" };
    private static readonly string[] BottomCap = { " ______ ", "|      |" };
    private const string Body = " |    | ";

    public int X { get; private set; }

    public Pipe(Game game, int x, int gapTop, int passLineX)
    {
        _game = game;
        _passLineX = passLineX;
        X = x;
        _gapTop = gapTop;
        _game.Tick += OnTick;
    }

    private void OnTick(Game sender)
    {
        X -= 1;
        if (!_passed && X + Width < _passLineX)
        {
            _passed = true;
            Passed?.Invoke(this);
        }
    }

    public void Draw(GameScreen screen)
    {
        int gapBottom = _gapTop + GapHeight;
        
        for (int y = 0; y < _gapTop - TopCap.Length; y++)
            screen.DrawSprite(new Position(X, y), new[] { Body }, Color.Green);
        
        for (int i = 0; i < TopCap.Length; i++)
            screen.DrawSprite(new Position(X, _gapTop - TopCap.Length + i), new[] { TopCap[i] }, Color.Green);
        
        for (int i = 0; i < BottomCap.Length; i++)
            screen.DrawSprite(new Position(X, gapBottom + i), new[] { BottomCap[i] }, Color.Green);
        
        for (int y = gapBottom + BottomCap.Length; y < _game.Height; y++)
            screen.DrawSprite(new Position(X, y), new[] { Body }, Color.Green);
    }

    public void Dispose()
    {
        _game.Tick -= OnTick;
    }

    public bool Collides(Position position)
    {
        if ((position.X >= X && position.X <= X + Width - 1) && (position.Y < _gapTop || position.Y >= _gapTop + GapHeight))
            return true;
        return false;
    }
}