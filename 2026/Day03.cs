using System.Drawing;

namespace AdventOfCode.Year2026;

public class Day03 : Solution
{
    public override string Example => @"";

    public override Answer One(string input)
    {
        var g = Grid.Parse(input, '.');
        var trees = g.Cells.Where(c => c.Value == '#').Select(c => c.Key);
        var t = 0;
        foreach (var tl in trees)
        {
            for (var size = 1; size <= g.Width - tl.X; size++)
            {
                if (
                    g[tl.X + size, tl.Y] == '#' &&
                    g[tl.X, tl.Y + size] == '#' &&
                    g[tl.X + size, tl.Y + size] == '#'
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
        var trees = g.Cells.Where(c => c.Value == '#').Select(c => c.Key);

        foreach (var a in trees)
        {
            foreach (var b in trees)
            {
                var dy = b.Y - a.Y;
                var dx = b.X - a.X;

                if (dy < 0 || dx < 1)
                    continue;

                if (
                    g[a.X - dy, a.Y + dx] == '#' &&
                    g[b.X - dy, b.Y + dx] == '#'
                )
                    t++;
            }
        }

        return t;
    }
}
