using System.Dynamic;
using System.Text.RegularExpressions;

namespace AdventOfCode.Year2026;

public class Day05 : Solution
{
    public override string Example => @"";

    public override Answer One(string input)
    {
        int t = 0;

        var buttons = input.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Replace("[", "").Replace("]", "")).ToList();
        buttons.Add("noop");

        var results = new HashSet<String>();

        foreach (var a in buttons)
            foreach (var b in buttons)
                foreach (var c in buttons)
                    results.Add(Emulate(a, b, c));

        return results.Sum(r => r.Int());
    }

    private string Emulate(params string[] buttons)
    {
        var v = "0";
        foreach (var b in buttons)
        {
            if (Regex.IsMatch(b, @"^\d$"))
            {
                if (v == "0")
                    v = b;
                else
                    v += b;
            }
            else if (Regex.IsMatch(b, @"^\*\d$"))
            {
                v = (v.Int() * (b[1] - '0')).ToString();
            }
            else if (Regex.IsMatch(b, @"^/\d$"))
            {
                v = (v.Int() / (b[1] - '0')).ToString();
            }
            else if (Regex.IsMatch(b, @"\d->\d$"))
            {
                v = v.Replace(b[0], b[3]);
            }
            else if (b == "oct")
            {
                v = Convert.ToString(v.Int(), 8);
            }
            else if (b == "bksp")
            {
                if (v.Length == 1)
                    v = "0";
                else
                    v = v.Substring(0, v.Length - 1);
            }
            else if (b == "noop")
            {
            }
            else
            {
                throw new Exception("Unknown button " + b);
            }
        }

        return v;
    }

    public override Answer Two(string input)
    {
        return 0;
    }
}
