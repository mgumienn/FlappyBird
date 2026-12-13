using System.Runtime.InteropServices;

namespace FlappyBird;
using Spectre.Console;

public class Bird : IDrawable, IDisposable
{
    private readonly Game _game;
    private const double Gravity = 0.5;
    private const double FlapStrength = -1.8;
    private const double MaxFallSpeed = 1.5;

    private double _y;
    private double _velocity;
    private const int SpriteHeight = 2;
    private readonly Position _startPosition;
    private readonly Predicate<Position> _isColliding;
    public event Action<Bird>? Hit;

    private static readonly string[] WingsUp =
    {
        @"  (o)>",
        @"<(^_) "
    };

    private static readonly string[] WingsDown =
    {
        @"  (o)>",
        @"<(v_) "
    };

    private string[] Sprite => _velocity < 0 ? WingsUp : WingsDown;
    
    public Position Position { get; private set; }

    public Bird(Game game, Position startPosition, Predicate<Position> isColliding)
    {
        _game = game;
        Position = startPosition;
        _startPosition = startPosition;
        _isColliding = isColliding;
        _game.Tick += OnTick;
        _game.FlapPressed += OnFlapPressed;
        _game.Restarted += OnRestarted;
    }

    private void OnTick(Game sender)
    {
        _velocity = Math.Min(_velocity + Gravity, MaxFallSpeed);
        _y = Math.Clamp(_y + _velocity, 0, _game.Height - SpriteHeight);
        Position = new Position(Position.X, (int)Math.Round(_y));

        if (IsHit()) Hit?.Invoke(this);
    }

    private void OnFlapPressed(Game sender)
    {
        _velocity = FlapStrength;
    }
    
    public void Dispose()
    {
        _game.Tick -= OnTick;
        _game.FlapPressed -= OnFlapPressed;
        _game.Restarted -= OnRestarted;
    }

    public void Draw(GameScreen screen)
    {
        screen.DrawSprite(Position, Sprite, Color.Yellow);
    }

    private bool IsHit()
    {
        for (int row = 0; row < Sprite.Length; row++)
        {
            for (int col = 0; col < Sprite[row].Length; col++)
            {
                if (Sprite[row][col] == ' ') continue;

                var cell = new Position(Position.X + col, Position.Y + row);
                if (_isColliding(cell)) return true;
            }
        }

        return false;
    }
    
    private void OnRestarted(Game sender)
    {
        Position = _startPosition;
        _y = _startPosition.Y;
        _velocity = 0;
    }
}