namespace FlappyBird;

public readonly struct Score : IEquatable<Score>
{
    public int Value { get; }

    public Score(int value)
    {
        Value = Math.Max(0, value);
    }

    public static Score operator +(Score score, int points) => new(score.Value + points);

    public static bool operator >(Score a, Score b) => a.Value > b.Value;
    public static bool operator <(Score a, Score b) => a.Value < b.Value;

    public static bool operator ==(Score a, Score b) => a.Equals(b);
    public static bool operator !=(Score a, Score b) => !a.Equals(b);

    public bool Equals(Score other) => Value == other.Value;
    public override bool Equals(object? obj) => obj is Score other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode();
    public override string ToString() => Value.ToString();
}