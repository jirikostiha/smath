using System.Numerics;

namespace SMath.Statistics;

/// <summary>Running means, second moments and co-moment of paired values (Welford's online update).</summary>
/// <remarks>
/// The textbook form <c>sum(ab) - sum(a) * sum(b) / n</c> subtracts two nearly equal large numbers
/// when the data sit far from zero, and loses every significant digit. The deviations from the
/// running means stay small, so this update keeps its precision independent of the offset.
/// <a href="https://en.wikipedia.org/wiki/Algorithms_for_calculating_variance#Covariance">Wikipedia</a>
/// </remarks>
internal struct CoMomentAccumulator
{
    private double _meanA;
    private double _meanB;
    private double _momentA;   // sum of (a - meanA)^2
    private double _momentB;   // sum of (b - meanB)^2
    private double _coMoment;  // sum of (a - meanA) * (b - meanB)

    public long Count { get; private set; }

    public void Add(double a, double b)
    {
        Count++;
        var deltaA = a - _meanA;
        var deltaB = b - _meanB;
        _meanA += deltaA / Count;
        _meanB += deltaB / Count;
        // the second factor is taken from the already updated mean, that is what makes
        // the update exact rather than an approximation of the two pass formula
        _momentA += deltaA * (a - _meanA);
        _momentB += deltaB * (b - _meanB);
        _coMoment += deltaA * (b - _meanB);
    }

    /// <summary> Moments of the pairs of two sequences. </summary>
    /// <exception cref="ArgumentException"> Sequences are not of the same length. </exception>
    public static CoMomentAccumulator FromPairs<N>(IEnumerable<N> aSequence, IEnumerable<N> bSequence)
        where N : INumberBase<N>
    {
        var accumulator = default(CoMomentAccumulator);

        using var aEnumerator = aSequence.GetEnumerator();
        using var bEnumerator = bSequence.GetEnumerator();

        while (aEnumerator.MoveNextWith(bEnumerator))
        {
            accumulator.Add(
                double.CreateChecked(aEnumerator.Current),
                double.CreateChecked(bEnumerator.Current));
        }

        return accumulator;
    }

    /// <summary> Moments of the pairs of two sequences, whose lengths the caller has checked. </summary>
    public static CoMomentAccumulator FromPairs<N>(ReadOnlySpan<N> aSequence, ReadOnlySpan<N> bSequence)
        where N : INumberBase<N>
    {
        var accumulator = default(CoMomentAccumulator);
        for (int i = 0; i < aSequence.Length; i++)
            accumulator.Add(double.CreateChecked(aSequence[i]), double.CreateChecked(bSequence[i]));

        return accumulator;
    }

    /// <summary> Sample covariance, undefined for less than two pairs. </summary>
    public readonly double SampleCovariance
        => Count > 1 ? _coMoment / (Count - 1) : double.NaN;

    /// <summary> Pearson correlation coefficient, undefined for less than two pairs or a constant sequence. </summary>
    public readonly double PearsonCoefficient
        => Count > 1 ? Coefficient(_coMoment, _momentA, _momentB) : double.NaN;

    /// <summary> Correlation coefficient from the moments, in the range [-1, 1], undefined when a moment is zero. </summary>
    public static double Coefficient(double coMoment, double momentA, double momentB)
    {
        // one root is exact for equal moments, two are needed when the product leaves the range of the type
        var product = momentA * momentB;
        var denominator = double.IsNormal(product)
            ? double.Sqrt(product)
            : double.Sqrt(momentA) * double.Sqrt(momentB);

        // rounding alone can take a full correlation over one
        return denominator != 0 ? double.Clamp(coMoment / denominator, -1d, 1d) : double.NaN;
    }
}
