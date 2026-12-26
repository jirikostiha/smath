using System.Numerics;

namespace SMath.Statistics;

/// <summary>Histogram.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Histogram">wikipedia</a></remarks>
public static class Histogram
{
    /// <summary>
    /// Get histogram. A number falls into the first bin whose bound it is strictly below.
    /// bin bounds indices: ---&lt;0--&lt;1----&lt;2---
    /// </summary>
    /// <param name="numbers"> data </param>
    /// <param name="bounds"> exclusive bin bounds, expected in ascending order </param>
    /// <returns>
    /// One bin more than there are bounds. The trailing bin collects everything at or above
    /// the last bound, it is not upper bounded and its <c>Bound</c> carries no meaning.
    /// </returns>
    /// <exception cref="OverflowException"> A count does not fit into the type. </exception>
    public static (N Bound, NInt Count)[] GetExclusive<N, NInt>(IEnumerable<N> numbers, IList<N> bounds)
        where N : INumberBase<N>, IComparisonOperators<N, N, bool>
        where NInt : IBinaryInteger<NInt>
        => Get<N, NInt>(numbers, bounds, isInclusive: false);

    /// <summary>
    /// Get histogram. A number falls into the first bin whose bound it does not exceed.
    /// bin bounds indices: ---0]--1]----2]---
    /// </summary>
    /// <param name="numbers"> data </param>
    /// <param name="bounds"> inclusive bin bounds, expected in ascending order </param>
    /// <returns>
    /// One bin more than there are bounds. The trailing bin collects everything above
    /// the last bound, it is not upper bounded and its <c>Bound</c> carries no meaning.
    /// </returns>
    /// <exception cref="OverflowException"> A count does not fit into the type. </exception>
    public static (N Bound, NInt Count)[] GetInclusive<N, NInt>(IEnumerable<N> numbers, IList<N> bounds)
        where N : INumberBase<N>, IComparisonOperators<N, N, bool>
        where NInt : IBinaryInteger<NInt>
        => Get<N, NInt>(numbers, bounds, isInclusive: true);

    /// <summary>
    /// Get histogram. A number falls into the first bin whose bound it is strictly below.
    /// bin bounds indices: ---&lt;0--&lt;1----&lt;2---
    /// </summary>
    /// <param name="numbers"> data </param>
    /// <param name="bounds"> exclusive bin bounds, expected in ascending order </param>
    /// <returns>
    /// One bin more than there are bounds. The trailing bin collects everything at or above
    /// the last bound, it is not upper bounded and its <c>Bound</c> carries no meaning.
    /// </returns>
    /// <exception cref="OverflowException"> A count does not fit into the type. </exception>
    public static (N Bound, NInt Count)[] GetExclusive<N, NInt>(ReadOnlySpan<N> numbers, ReadOnlySpan<N> bounds)
        where N : INumberBase<N>, IComparisonOperators<N, N, bool>
        where NInt : IBinaryInteger<NInt>
        => Get<N, NInt>(numbers, bounds, isInclusive: false);

    /// <summary>
    /// Get histogram. A number falls into the first bin whose bound it does not exceed.
    /// bin bounds indices: ---0]--1]----2]---
    /// </summary>
    /// <param name="numbers"> data </param>
    /// <param name="bounds"> inclusive bin bounds, expected in ascending order </param>
    /// <returns>
    /// One bin more than there are bounds. The trailing bin collects everything above
    /// the last bound, it is not upper bounded and its <c>Bound</c> carries no meaning.
    /// </returns>
    /// <exception cref="OverflowException"> A count does not fit into the type. </exception>
    public static (N Bound, NInt Count)[] GetInclusive<N, NInt>(ReadOnlySpan<N> numbers, ReadOnlySpan<N> bounds)
        where N : INumberBase<N>, IComparisonOperators<N, N, bool>
        where NInt : IBinaryInteger<NInt>
        => Get<N, NInt>(numbers, bounds, isInclusive: true);

    private static (N Bound, NInt Count)[] Get<N, NInt>(IEnumerable<N> numbers, IList<N> bounds, bool isInclusive)
        where N : INumberBase<N>, IComparisonOperators<N, N, bool>
        where NInt : IBinaryInteger<NInt>
    {
        var keys = new N[bounds.Count];
        bounds.CopyTo(keys, 0);
        var bins = Bins<N, NInt>(keys);

        foreach (var number in numbers)
            checked { bins[BinIndex(number, keys, isInclusive)].Count += NInt.One; }

        return bins;
    }

    private static (N Bound, NInt Count)[] Get<N, NInt>(ReadOnlySpan<N> numbers, ReadOnlySpan<N> bounds, bool isInclusive)
        where N : INumberBase<N>, IComparisonOperators<N, N, bool>
        where NInt : IBinaryInteger<NInt>
    {
        var keys = bounds.ToArray();
        var bins = Bins<N, NInt>(keys);

        foreach (var number in numbers)
            checked { bins[BinIndex(number, keys, isInclusive)].Count += NInt.One; }

        return bins;
    }

    // creates the empty bins and turns the bounds into the keys of the binary search
    private static (N Bound, NInt Count)[] Bins<N, NInt>(Span<N> bounds)
        where N : INumberBase<N>, IComparisonOperators<N, N, bool>
        where NInt : IBinaryInteger<NInt>
    {
        var bins = new (N Bound, NInt Count)[bounds.Length + 1];
        for (int i = 0; i < bounds.Length; i++)
        {
            bins[i] = (bounds[i], NInt.Zero);
            // a bound out of the ascending order, or NaN, is never the first one to fit, the bound before it takes its place
            if (i > 0 && !(bounds[i] > bounds[i - 1]) && !N.IsNaN(bounds[i - 1]))
                bounds[i] = bounds[i - 1];
        }

        return bins;
    }

    // the last bin has no upper bound, everything above the last bound and NaN falls into it
    private static int BinIndex<N>(N number, ReadOnlySpan<N> keys, bool isInclusive)
        where N : INumberBase<N>, IComparisonOperators<N, N, bool>
    {
        var low = 0;
        for (var length = keys.Length; length > 0;)
        {
            var half = (length + 1) / 2;
            var key = keys[low + half - 1];
            // multiplied instead of branched, the comparison of random numbers is unpredictable to the processor
            low += half * ((isInclusive ? number <= key : number < key) ? 0 : 1);
            length -= half;
        }

        return low;
    }
}
