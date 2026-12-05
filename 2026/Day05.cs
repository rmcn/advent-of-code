using System.Dynamic;
using System.Text.RegularExpressions;

namespace AdventOfCode.Year2026;

public class Day05 : Solution
{
    public override string Example => @"";

    public override Answer One(string input)
    {
        var buttons = Parse(input);
        buttons.Add("noop");

        var results = new HashSet<string>();

        foreach (var a in buttons)
            foreach (var b in buttons)
                foreach (var c in buttons)
                    results.Add(StepEach(a, b, c));

        return results.Sum(r => r.Int());
    }

    private static List<string> Parse(string input)
        => input
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Replace("[", "").Replace("]", ""))
            .ToList();

    private string StepEach(params string[] buttons)
    {
        var v = "0";
        foreach (var b in buttons)
            v = Step(v, b);

        return v;
    }

    private string Step(string v, string b)
    {
        if (Regex.IsMatch(b, @"^\d$"))
        {
            if (v == "0")
                return b;
            else
                return v + b;
        }
        else if (Regex.IsMatch(b, @"^\*\d$"))
        {
            return (v.Int() * (b[1] - '0')).ToString();
        }
        else if (Regex.IsMatch(b, @"^/\d$"))
        {
            return (v.Int() / (b[1] - '0')).ToString();
        }
        else if (Regex.IsMatch(b, @"\d->\d$"))
        {
            return v.Replace(b[0], b[3]);
        }
        else if (b == "oct")
        {
            return Convert.ToString(v.Int(), 8);
        }
        else if (b == "bksp")
        {
            if (v.Length == 1)
                return "0";
            else
                return v.Substring(0, v.Length - 1);
        }
        else if (b == "noop")
        {
            return v;
        }
        else
        {
            throw new Exception("Unknown button " + b);
        }
    }

    public override Answer Two(string input)
    {
        var buttons = Parse(input);
        var results = new HashSet<string>();
        Recurse(results, "0", buttons);

        return results.Sum(r => r.Int());
    }

    private void Recurse(HashSet<string> results, string v, List<string> buttons)
    {
        if (results.Contains(v))
            return;
        
        if (v.Length > 4)
            return;
        
        results.Add(v);

        foreach(var b in buttons)
        {
            Recurse(results, Step(v, b), buttons);
        }
    }
}
