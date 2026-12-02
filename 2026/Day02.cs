namespace AdventOfCode.Year2026;

public class Day02 : Solution
{
    public override string Example => @"groovyyoyo";


    private Dictionary<(char, char), int> Distances()
    {
        var d = new Dictionary<(char, char), int>();
        var rainbow = "roygbv";
        var doubleRainbow = rainbow + rainbow;

        foreach (var s in rainbow)
        {
            foreach (var e in rainbow)
            {
                var si = doubleRainbow.IndexOf(s);
                var dist = doubleRainbow.IndexOf(e, si + 1) - si;
                d.Add((s, e), dist);
            }
        }
        return d;
    }

    public override Answer One(string input)
    {
        var dists = Distances();
        return ("r" + input.Trim()).Zip(input.Trim()).Sum(p => dists[(p.First, p.Second)]);
    }

    public override Answer Two(string input)
    {
        var t = 0;
        var dists = Distances();
        var counts = input.Trim().GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());

        var curr = 'r';

        while (true)
        {
            var nextOptions = counts.Where(p => p.Value != 0).OrderByDescending(p => dists[(curr, p.Key)]).ToList();
            if (nextOptions.Count == 0)
                return t;
            var next = nextOptions.First();
            t += dists[(curr, next.Key)] + 6 * (next.Value - 1);
            counts[next.Key] = 0;
            curr = next.Key;
        }

        return 0;
    }
}
