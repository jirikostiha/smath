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

        // powers out of range are evaluated in a second pass, and the sequence may be enumerable only once
        return Eval<N>(sequence.ToArray().AsSpan(), p);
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

        var sumPow = PowerSum(sequence, p, 1d);
        if (!double.IsNormal(sumPow))
        {
            // The powers left the range of double. Divided by the number that dominates the mean they are at most 1.
            var scale = DominantMagnitude(sequence, p);
            if (double.IsFinite(scale) && scale != 0)
                return scale * double.Pow(PowerSum(sequence, p, scale) / sequence.Length, 1d / p);
        }

        return double.Pow(sumPow / sequence.Length, 1d / p);
    }

    private static double PowerSum<N>(ReadOnlySpan<N> sequence, double p, double scale)
        where N : INumberBase<N>
    {
        double sumPow = 0;
        for (int i = 0; i < sequence.Length; i++)
            sumPow += double.Pow(double.CreateChecked(sequence[i]) / scale, p);

        return sumPow;
    }

    // the largest magnitude of a positive and the smallest one of a negative exponent
    private static double DominantMagnitude<N>(ReadOnlySpan<N> sequence, double p)
        where N : INumberBase<N>
    {
        var dominant = double.Abs(double.CreateChecked(sequence[0]));
        for (int i = 1; i < sequence.Length; i++)
        {
            var magnitude = double.Abs(double.CreateChecked(sequence[i]));
            dominant = p > 0 ? double.Max(dominant, magnitude) : double.Min(dominant, magnitude);
        }

        return dominant;
    }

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
