using System.Numerics;

namespace SMath.Statistics;

/// <summary>Generalized mean or power mean or Hölder mean.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Generalized_mean">Wikipedia</a></remarks>
public static class GeneralizedMean
{
    /// <summary>Mean of the exponent <paramref name="p"/>, the maximum at positive and the minimum at negative infinity.</summary>
    public static double Eval<N>(IEnumerable<N> sequence, double p)
        where N : INumberBase<N>
    {
        if (p == 0) return GeometricMean.Eval(sequence);
        if (p == 1) return ArithmeticMean.Eval(sequence);
        if (p == 2) return QuadraticMean.Eval(sequence);
        if (p == -1) return HarmonicMean.Eval(sequence);
        if (p == 3) return CubicMean.Eval(sequence);
        if (double.IsInfinity(p)) return Limit(sequence, p);

        double sumPow = 0;
        int count = 0;

        foreach (var val in sequence)
        {
            var d = double.CreateChecked(val);
            sumPow += double.Pow(d, p);
            count++;
        }

        if (count == 0) return double.NaN;

        return double.Pow(sumPow / count, 1d / p);
    }

    public static double Eval<N>(ReadOnlySpan<N> sequence, double p)
        where N : INumberBase<N>
    {
        if (sequence.Length == 0) return double.NaN;
        if (p == 0) return GeometricMean.Eval(sequence);
        if (p == 1) return ArithmeticMean.Eval(sequence);
        if (p == 2) return QuadraticMean.Eval(sequence);
        if (p == -1) return HarmonicMean.Eval(sequence);
        if (p == 3) return CubicMean.Eval(sequence);
        if (double.IsInfinity(p)) return Limit(sequence, p);

        double sumPow = 0;

        for (int i = 0; i < sequence.Length; i++)
        {
            var d = double.CreateChecked(sequence[i]);
            sumPow += double.Pow(d, p);
        }

        return double.Pow(sumPow / sequence.Length, 1d / p);
    }

    private static double Limit<N>(IEnumerable<N> sequence, double p)
        where N : INumberBase<N>
        => Limit<N>(sequence.ToArray().AsSpan(), p);

    // the limit of the mean towards an infinite exponent
    private static double Limit<N>(ReadOnlySpan<N> sequence, double p)
        where N : INumberBase<N>
    {
        if (sequence.Length == 0) return double.NaN;

        var limit = double.CreateChecked(sequence[0]);
        for (int i = 1; i < sequence.Length; i++)
        {
            var d = double.CreateChecked(sequence[i]);
            limit = p > 0 ? double.Max(limit, d) : double.Min(limit, d);
        }

        return limit;
    }
}
