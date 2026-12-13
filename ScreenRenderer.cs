using System.Text;
using Spectre.Console;

namespace FlappyBird;

public static class ScreenRenderer
{
    public static Panel ToPanel(GameScreen screen)
    {
        var paragraph = new Paragraph();

        for (int y = 0; y < screen.Height; y++)
        {
            var run = new StringBuilder();
            var runColor = screen[0, y].Color;

            for (int x = 0; x < screen.Width; x++)
            {
                var cell = screen[x, y];
                if (!cell.Color.Equals(runColor))
                {
                    paragraph.Append(run.ToString(), new Style(runColor));
                    run.Clear();
                    runColor = cell.Color;
                }
                run.Append(cell.Symbol);
            }

            paragraph.Append(run.ToString(), new Style(runColor));
            if (y < screen.Height - 1) paragraph.Append("\n");
        }

        return new Panel(paragraph)
        {
            Header = new PanelHeader("FlappyBird", Justify.Center),
            Border = BoxBorder.Double,
            BorderStyle = new Style(Color.Aqua),
            Padding = new Padding(0, 0)
        };
    }

    public static Panel ToGameOverPanel(int width, int height, string details)
    {
        var content = new Rows(
            new FigletText("GAME OVER") { Color = Color.Red },
            new Text(""),
            new Markup($"[bold]{Markup.Escape(details)}[/]").Centered(),
            new Text(""),
            new Markup("[grey]R - zagraj ponownie    Esc - wyjście[/]").Centered());

        int topPadding = Math.Max(0, (height - 10) / 2);

        return new Panel(new Padder(new Align(content, HorizontalAlignment.Center), new Padding(0, topPadding, 0, 0)))
        {
            Header = new PanelHeader("FlappyBird", Justify.Center),
            Border = BoxBorder.Double,
            BorderStyle = new Style(Color.Red),
            Padding = new Padding(0, 0),
            Width = width + 2,
            Height = height + 2
        };
    }
}