using System.Drawing;

namespace AdventOfCode.Year2026;

public class Day03 : Solution
{
    public override string Example => @"";

    public override Answer One(string input)
    {
        var g = Grid.Parse(input, '.');
        var t = 0;
        foreach (var tl in g.Cells)
        {
            if (tl.Value != '#')
                continue;

            for (var col = tl.Key.X + 1; col <= g.Width; col++)
            {
                var size = col - tl.Key.X;
                if (
                    g[new Point(tl.Key.X + size, tl.Key.Y)] == '#' &&
                    g[new Point(tl.Key.X, tl.Key.Y + size)] == '#' &&
                    g[new Point(tl.Key.X + size, tl.Key.Y + size)] == '#'
                )
                {
                    t++;
                }
            }
        }

        return t;
    }

    public override Answer Two(string input)
    {
        var g = Grid.Parse(input, '.');
        var t = 0;
        var trees = g.Cells.Where(c => c.Value == '#');

        foreach (var a in trees)
        {
            foreach (var b in trees)
            {
                var dy = b.Key.Y - a.Key.Y;
                var dx = b.Key.X - a.Key.X;

                if (dy < 0 || dx < 1)
                    continue;

                if (
                    g[new Point(a.Key.X - dy, a.Key.Y + dx)] == '#' &&
                    g[new Point(b.Key.X - dy, b.Key.Y + dx)] == '#'
                )
                    t++;
            }
        }

        return t;
    }
}
