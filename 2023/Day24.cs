using System.Text.RegularExpressions;

namespace AdventOfCode.Year2023;

public class Day24 : Solution
{
    public override string Example => @"";

    public record V3(double X, double Y, double Z);

    public class Hailstone
    {
        public V3 P { get; set; }
        public V3 V { get; set; }
        public double M { get; set; }

        public Hailstone(V3 p, V3 v)
        {
            P = p;
            V = v;
            M = V.Y / V.X;
        }

        public bool InFutureXY(V3 f)
        {
            var xInFuture = (V.X < 0) ? f.X <= P.X : f.X >= P.X;
            var yInFuture = (V.Y < 0) ? f.Y <= P.Y : f.Y >= P.Y;
            return xInFuture && yInFuture;
        }

        public bool Parallel(Hailstone other) => M == other.M;

        public V3 Intersect(Hailstone other)
        {
            var x1 = P.X; var y1 = P.Y;
            var x2 = P.X + V.X * 100000.0; var y2 = P.Y + V.Y * 100000.0;

            var x3 = other.P.X; var y3 = other.P.Y;
            var x4 = other.P.X + other.V.X * 100000.0; var y4 = other.P.Y + other.V.Y * 100000.0;

            var px =
                ((x1 * y2 - y1 * x2) * (x3 - x4) - (x1 - x2) * (x3 * y4 - y3 * x4))
                /
                ((x1 - x2) * (y3 - y4) - (y1 - y2) * (x3 - x4));

            var py =
                ((x1 * y2 - y1 * x2) * (y3 - y4) - (y1 - y2) * (x3 * y4 - y3 * x4))
                /
                ((x1 - x2) * (y3 - y4) - (y1 - y2) * (x3 - x4));

            return new V3(px, py, 0);
        }
    }

    public Hailstone ParseHailstone(string s)
    {
        var parts = s.Split('@');
        var p = parts[0].Split(',').Select(a => double.Parse(a.Trim())).ToList();
        var v = parts[1].Split(',').Select(a => double.Parse(a.Trim())).ToList();

        return new Hailstone(new V3(p[0], p[1], p[2]), new V3(v[0], v[1], v[2]));
    }

    public record V3Dec(decimal X, decimal Y, decimal Z);

    public class HailstoneTwo
    {
        public HailstoneTwo(V3Dec p, V3Dec v)
        {
            P = p;
            V = v;
        }

        public V3Dec P { get; set; }
        public V3Dec V { get; set; }
    }


    public HailstoneTwo ParseHailstoneTwo(string s)
    {
        var parts = s.Split('@');
        var p = parts[0].Split(',').Select(a => decimal.Parse(a.Trim())).ToList();
        var v = parts[1].Split(',').Select(a => decimal.Parse(a.Trim())).ToList();

        return new HailstoneTwo(new V3Dec(p[0], p[1], p[2]), new V3Dec(v[0], v[1], v[2]));
    }



    public override Answer One(string input)
    {
        var hailstones = input.Lines().Where(IsNotBlank).Select(ParseHailstone).ToList();
        double min = hailstones.Count == 5 ? 7 : 200000000000000;
        double max = hailstones.Count == 5 ? 27 : 400000000000000;

        int t = 0;
        for (int i = 0; i < hailstones.Count - 1; i++)
        {
            var a = hailstones[i];
            for (int j = i + 1; j < hailstones.Count; j++)
            {
                var b = hailstones[j];

                if (a.Parallel(b))
                    continue;

                var p = a.Intersect(b);

                if (p.X >= min && p.X <= max && p.Y >= min && p.Y <= max && a.InFutureXY(p) && b.InFutureXY(p))
                    t++;
            }
        }

        return t;
    }

    public override Answer Two(string input)
    {
        // For a single hailstone, when the rock hits at time `t` we have the set of equations:
        //   rPx + t * rVx = h1Px + t * h1Vx
        //   rPy + t * rVy = h1Py + t * h1Vy
        //   rPz + t * rVz = h1Pz + t * h1Vz
        // The rock params and t are all unknowns. Sadly these are not linear equations of the form
        // `a*c1 + b*c2 + ... = c`, because `t * rVx` is not a linear term (it multiplies two unknowns).
        // We must use algebra to transform to a set of linear equations.

        // First eliminate `t`. Re-arrange one of these (x dimension) for `t`:
        //   rPx + t*rVx = hPx + t*hVx
        //   t*rVx = hPx + t*hVx - rPx
        //   t*rVx - t*hVx = hPx- rPx
        //   t(rVx - hVx) = hPx- rPx
        //   t = (hPx - rPx) / (rVx - hVx)

        // Each z,y,z dimension has equal t for the same hailstone, so we can say their RHSs are equal
        // E.g. using x and y:
        //   (hPx - rPx) / (rVx - hVx) = (hPy - rPy) / (rVy - hVy)
        // Cross multiply
        //   (hPx - rPx) * (rVy - hVy) = (hPy - rPy) * (rVx - hVx)
        // This is still non-linear, we have terms with two unknown rock vars multiplied.
        // Re-arrange to get terms with two rock variables on one side:
        //   rPy*rVx - rPx*rVy = hPy*rVx - hPy*hVx + rPy*hVx - hPx*rVy + hPx*hVy - rPx*hVy

        // Consider doing the same with a second hailstone, it will have the same LHS (same initial rock params) so we can say their RHSs are equal
        // h1Py*rVx - h1Py*h1Vx + rPy*h1Vx - h1Px*rVy + h1Px*h1Vy - rPx*h1Vy = h2Py*rVx - h2Py*h2Vx + rPy*h2Vx - h2Px*rVy + h2Px*h2Vy - rPx*h2Vy
        // Re-arrange to be a linear equation:
        // h1Py*rVx - h2Py*rVx + rPy*h1Vx - rPy*h2Vx - h1Px*rVy + h2Px*rVy - rPx*h1Vy + rPx*h2Vy = h1Py*h1Vx - h2Py*h2Vx  + h2Px*h2Vy - h1Px*h1Vy
        // (h1Py - h2Py)*rVx + (h1Vx - h2Vx)*rPy + (-h1Px + h2Px)*rVy + (-h1Vy + h2Vy)*rPx = h1Py*h1Vx - h2Py*h2Vx  + h2Px*h2Vy - h1Px*h1Vy

        var hailstones = input.Lines().Where(IsNotBlank).Select(ParseHailstoneTwo).ToList();

        decimal[][] mXY =
        [
            GetRowXY(hailstones[0], hailstones[1]),
            GetRowXY(hailstones[1], hailstones[2]),
            GetRowXY(hailstones[2], hailstones[3]),
            GetRowXY(hailstones[3], hailstones[4])
        ];
        var solsXY = BackSub(GaussianElimination(mXY), 4).Single();
        LogEx(string.Join(", ", solsXY));

        decimal[][] mXZ =
        [
            GetRowXZ(hailstones[0], hailstones[1]),
            GetRowXZ(hailstones[1], hailstones[2]),
            GetRowXZ(hailstones[2], hailstones[3]),
            GetRowXZ(hailstones[3], hailstones[4])
        ];
        var solsXZ = BackSub(GaussianElimination(mXZ), 4).Single();
        LogEx(string.Join(", ", solsXZ));

        //  solsXY contains rVx, rPy, rVy, rPx
        //  solsXZ contains rVx, rPz, rVz, rPx
        //                    0,   1,   2,   3

        //                      rPy +.      rPx +       rPz
        return Math.Round(solsXY[1] + solsXY[3] + solsXZ[1]);
    }

    private static decimal[] GetRowXY(HailstoneTwo h1, HailstoneTwo h2)
    {
        return
        [
            h1.P.Y - h2.P.Y,
            h1.V.X - h2.V.X,
            h2.P.X - h1.P.X,
            h2.V.Y - h1.V.Y,
            h1.P.Y * h1.V.X - h2.P.Y * h2.V.X  + h2.P.X * h2.V.Y - h1.P.X * h1.V.Y
        ];
    }

    private static decimal[] GetRowXZ(HailstoneTwo h1, HailstoneTwo h2)
    {
        return
        [
            h1.P.Z - h2.P.Z,
            h1.V.X - h2.V.X,
            h2.P.X - h1.P.X,
            h2.V.Z - h1.V.Z,
            h1.P.Z * h1.V.X - h2.P.Z * h2.V.X  + h2.P.X * h2.V.Z - h1.P.X * h1.V.Z
        ];
    }


    /// <summary>
    /// Transform an augmented matrix into row echelon form using gaussian elimination.
    /// </summary>
    decimal[][] GaussianElimination(decimal[][] augmentedMatrix)
    {
        // Deep clone
        var m = (decimal[][])augmentedMatrix.Clone();
        for(var i = 0; i < m.Length; i++)
        {
            m[i] = (decimal[])m[i].Clone();
        }

        //console.log('Start', m.map((r) => r.join(', ')))

        var pr = 0;
        var pc = 0;
        // for each column (except augment col at end), and handling shortage of rows
        while (pc < m[0].Length - 1 && pr < m.Length)
        {
            var bestRow = LargestNonZero(m, pr, pc);

            //console.log(`pivot r`, pr, 'c', pc, 'best row', bestRow)

            if (bestRow == -1)
            {
                pc += 1;
                continue;
            }

            // swap best row into pivot row
            if (pr != bestRow)
            {
                var temp =  m[bestRow];
                m[bestRow] = m[pr];
                m[pr] = temp;
            }

            //console.log('Swapped', m.map((r) => r.join(', ')))

            // for each row below the pivot subtract multiple of pivot to zero col p
            for (var r = pr + 1; r < m.Length; r++)
            {
                var f = m[r][pc] / m[pr][pc];
                for (var c = pc; c < m[0].Length; c++)
                {
                    m[r][c] = m[r][c] - m[pr][c] * f;
                }
            }

            pc += 1;
            pr += 1;
            //console.log('Applied', m.map((r) => r.join(', ')))
        }

        return m;
    }

    int LargestNonZero(decimal[][] m, int pr, int pc)
    {
        var maxRow = -1;
        decimal maxValue = 0;
        for (var r = pr; r < m.Length; r++)
        {
            if (m[r][pc] != 0 && Math.Abs(m[r][pc]) > maxValue)
            {
                maxRow = r;
                maxValue = Math.Abs(m[r][pc]);
            }
        }

        return maxRow;
    }


    List<decimal[]> BackSub(decimal[][] m, int maxPresses)
    {
        List<decimal[]> sols = new List<decimal[]>();
        decimal[] sol = new decimal[m[0].Length - 1];
        BackSubRow(m, m.Length - 1, sol, 0, sols, maxPresses);
        return sols;
    }

    void BackSubRow(
        decimal[][] m,
        int r,
        decimal[] sol,
        int solCount,
        List<decimal[]> sols,
        int maxPresses
    )
    {
        if (r < 0) {
            sols.Add(sol);
            return;
        }

        var row = m[r];

        // Skip zero columns
        var c = 0;
        for (c = 0; c < row.Length - 1 - solCount; c++)
        {
            if (Math.Round(row[c], 5) != 0)
            {
                break;
            }
        }

        var unknownCount = row.Length - 1 - solCount - c;

        //console.log('Unknown', unknownCount, c, sol)

        if (unknownCount == 1)
        {
            decimal knownTotal = SumKnown(row, sol, solCount);
            var solVal = Math.Round((row.Last() - knownTotal) / row[c], 5);

            sol[sol.Length - 1 - solCount] = solVal;
            BackSubRow(m, r - 1, sol, solCount + 1, sols, maxPresses);
        }
        else if (unknownCount == 0)
        {
            // nowt to do
            BackSubRow(m, r - 1, sol, solCount, sols, maxPresses);
        }
        else if (unknownCount >= 2)
        {
            // one free var, try several values from 0 onwards, stop when too big?
            for (var solVal = 0; solVal <= maxPresses; solVal++)
            {
                sol[sol.Length - 1 - solCount] = solVal;
                BackSubRow(m, r, (decimal[])sol.Clone(), solCount + 1, sols, maxPresses);
            }
        }
        else
        {
            throw new Exception($"Unsuppored {unknownCount}");
        }
    }

    decimal SumKnown(decimal[] row, decimal[] sol, int solCount)
    {
        decimal t = 0;
        for (var i = sol.Length - solCount; i < sol.Length; i++)
        {
            t += row[i] * sol[i];
        }

        return t;
    }

    bool IsInteger(decimal solVal)
    {
        return decimal.IsInteger(Math.Round(solVal, 5));
    }
}
