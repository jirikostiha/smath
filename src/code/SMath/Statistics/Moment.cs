using System.Numerics;

namespace SMath.Statistics;

/// <summary>Central moment of a data set.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Central_moment">Wikipedia</a></remarks>
public static class Moment
{
    public static double Eval<N>(IEnumerable<N> sequence, int degree)
        where N : INumberBase<N>
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(degree, 1);

        // the mean and the deviations need two passes over the data, so a sequence which
        // cannot be enumerated twice is buffered instead of being walked a second time
        var list = sequence as IReadOnlyList<N> ?? sequence.ToArray();
        if (list.Count == 0) return double.NaN;

        var mean = ArithmeticMean.Eval(list);
        double sum = 0;

        for (int i = 0; i < list.Count; i++)
        {
            var diff = double.CreateChecked(list[i]) - mean;
            sum += double.Pow(diff, degree);
        }

        return sum / list.Count;
    }

    public static double Eval<N>(ReadOnlySpan<N> sequence, int degree)
        where N : INumberBase<N>
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(degree, 1);
        if (sequence.Length == 0) return double.NaN;

        var mean = ArithmeticMean.Eval(sequence);
        double sum = 0;

        for (int i = 0; i < sequence.Length; i++)
        {
            var diff = double.CreateChecked(sequence[i]) - mean;
            sum += double.Pow(diff, degree);
        }

        return sum / sequence.Length;
    }
}

/// <summary>Standardized moment of a data set.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Standardized_moment">Wikipedia</a></remarks>
public static class StandardizedMoment
{
    public static double Eval<N>(IEnumerable<N> sequence, int degree)
        where N : INumberBase<N>
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(degree, 1);

        var list = sequence as IReadOnlyList<N> ?? sequence.ToArray();
        if (list.Count == 0) return double.NaN;

        var mean = ArithmeticMean.Eval(list);
        double sumK = 0;

        for (int i = 0; i < list.Count; i++)
        {
            var diff = double.CreateChecked(list[i]) - mean;
            sumK += double.Pow(diff, degree);
        }

        var mk = sumK / list.Count;

        // the running mean of a constant sequence is exact, the mean above is rounded and leaves a false deviation
        var stdev = StandardDeviation.Population.Eval(list);
        if (stdev == 0) return double.NaN;

        // exact by definition, the shortcut only after the checks keeps the degrees consistent:
        // an empty or a constant sequence has no standardized moment of any degree
        if (degree == 1) return 0d;
        if (degree == 2) return 1d;

        return mk / double.Pow(stdev, degree);
    }

    public static double Eval<N>(ReadOnlySpan<N> sequence, int degree)
        where N : INumberBase<N>
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(degree, 1);
        if (sequence.Length == 0) return double.NaN;

        var mean = ArithmeticMean.Eval(sequence);
        double sumK = 0;

        for (int i = 0; i < sequence.Length; i++)
        {
            var diff = double.CreateChecked(sequence[i]) - mean;
            sumK += double.Pow(diff, degree);
        }

        var mk = sumK / sequence.Length;

        // the running mean of a constant sequence is exact, the mean above is rounded and leaves a false deviation
        var stdev = StandardDeviation.Population.Eval(sequence);
        if (stdev == 0) return double.NaN;

        // exact by definition, the shortcut only after the checks keeps the degrees consistent:
        // an empty or a constant sequence has no standardized moment of any degree
        if (degree == 1) return 0d;
        if (degree == 2) return 1d;

        return mk / double.Pow(stdev, degree);
    }
}
