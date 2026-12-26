using System.Numerics;

namespace SMath.Statistics;

/// <summary>Median.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Median">Wikipedia</a></remarks>
public static class Median
{
    public static double Eval<N>(IEnumerable<N> numbers)
        where N : INumberBase<N>
        => Evaluate(numbers.Select(n => double.CreateChecked(n)).ToArray());

    public static double Eval<N>(ReadOnlySpan<N> numbers)
        where N : INumberBase<N>
        => Evaluate(numbers.ToDoubles());

    // the array is sorted in place
    private static double Evaluate(double[] array)
    {
        if (array.Length == 0) return double.NaN;

        Array.Sort(array);
        if (double.IsNaN(array[0])) return double.NaN; // sorted before every number

        int mid = array.Length / 2;

        if (array.Length % 2 != 0)
            return array[mid];
        else
            return (array[mid - 1] + array[mid]) / 2d;
    }
}
