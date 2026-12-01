namespace AdventOfCode.Year2026;

public class Day01 : Solution
{
    public override string Example => @"";

    private IEnumerable<int> BoxesByCount(string input)
        => input.Ints().GroupBy(i => i).OrderBy(g => g.Count()).Select(g => g.First());

    public override Answer One(string input) => BoxesByCount(input).TakeLast(3).Product();
    public override Answer Two(string input) => BoxesByCount(input).Take(3).Product();
}
