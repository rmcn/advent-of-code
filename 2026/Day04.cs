using System.Dynamic;

namespace AdventOfCode.Year2026;

public class Day04 : Solution
{
    public override string Example => @"";


    int MinLength(string barcode)
    {
        for (int n = 1; n <= barcode.Length; n++)
            if (TryLength(n, barcode))
                return n;
        throw new Exception();
    }

    private bool TryLength(int n, string barcode)
    {
        // We're trying to construct a repeating pattern of length n.
        // Start off with a wildcard pattern of n '?' characters.
        // Overlay the pattern on the start of the barcode, and copy known chars from the barcode into the pattern.
        // Do the same for the next repeat position overlayed on the barcode, this time if any of the chars from
        // the barcode are already allocated in the pattern (and allocated to a diff char) then this length is impossible.
        var pattern = new string('?', n).ToCharArray();
        for (int i = 0; i < barcode.Length; i += n)
        {
            for (int j = 0; j < n && i + j < barcode.Length; j++)
            {
                var c = barcode[j + i];

                if (c == '?')
                    continue; // the barcode has a ? in this position, it'll match any colour in the pattern

                if (pattern[j] != '?' && pattern[j] != c)
                    return false; // two different colours clash for same pattern char

                pattern[j] = c;
            }            
        }
        LogEx(barcode + ": " + new string(pattern) + " " + pattern.Length);
        return true;
    }

    public override Answer One(string input)
        => input.Lines().Where(IsNotBlank).Sum(MinLength);



    public override Answer Two(string input)
        => MinLength(input.Replace("\n", "").Trim());
}
