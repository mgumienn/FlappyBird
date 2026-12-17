using FlappyBird;

const int BirdX = 5;

var width = Math.Max(90, Console.WindowWidth - 3);
var height = Math.Clamp(Console.WindowHeight - 10, 16, 30);

var game = new Game(width, height);
var random = new Random();

using var pipes = new PipeManager(
    game,
    () => random.Next(3, game.Height - Pipe.GapHeight - 2),
    BirdX);
using var bird = new Bird(game, (BirdX, 10), position => pipes.Collides(position));
using var score = new ScoreBoard(game, pipes);
using var logger = new Logger(game, bird, pipes);

bird.Hit += _ => game.EndRound();
game.GameOverDetails = () => $"Score: {score.Current}    Best score: {score.BestScore}";

game.AddDrawable(bird);
game.AddDrawable(pipes);
game.AddDrawable(score);
game.Footer = logger.Render;

game.Run();