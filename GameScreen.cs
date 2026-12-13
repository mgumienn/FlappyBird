using Spectre.Console;

namespace FlappyBird;

public readonly record struct Cell(char Symbol, Color Color);

public class GameScreen
{
    private readonly Cell[,] _cells;

    public int Width { get; }
    public int Height { get; }

    public GameScreen(int width, int height)
    {
        Width = width;
        Height = height;
        _cells = new Cell[width, height];
        Clear();
    }

    public Cell this[int x, int y] => _cells[x, y];

    public void Clear()
    {
        for (int x = 0; x < Width; x++)
        for (int y = 0; y < Height; y++)
            _cells[x, y] = new Cell(' ', Color.Default);
    }

    public void Put(int x, int y, char symbol, Color color)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height) return;
        _cells[x, y] = new Cell(symbol, color);
    }

    public void DrawSprite(Position origin, string[] sprite, Color color, bool solid = false)
    {
        for (int row = 0; row < sprite.Length; row++)
        for (int col = 0; col < sprite[row].Length; col++)
            if (solid || sprite[row][col] != ' ')
                Put(origin.X + col, origin.Y + row, sprite[row][col], color);
    }
}