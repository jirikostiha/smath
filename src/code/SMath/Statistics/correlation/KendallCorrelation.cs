namespace SMath.Statistics;

using System;
using System.Collections.Generic;
using System.Numerics;

/// <summary>Kendall's tau-b rank correlation coefficient.</summary>
/// <remarks>
/// The tau-b variant corrects for ties in either sequence.
/// <a href="https://en.wikipedia.org/wiki/Kendall_rank_correlation_coefficient">wikipedia</a>
/// </remarks>
public static class KendallCorrelation
{
    public static double Eval<N>(IEnumerable<N> aSequence, IEnumerable<N> bSequence)
        where N : INumberBase<N>
        => Evaluate(ToDoubles(aSequence), ToDoubles(bSequence));

    public static double Eval<N>(ICollection<N> aSequence, ICollection<N> bSequence)
        where N : INumberBase<N>
    {
        if (aSequence.Count != bSequence.Count)
            throw new ArgumentException("Inconsistent length of sequences.");

        return Evaluate(ToDoubles(aSequence), ToDoubles(bSequence));
    }

    public static double Eval<N>(ReadOnlySpan<N> aSequence, ReadOnlySpan<N> bSequence)
        where N : INumberBase<N>
    {
        if (aSequence.Length != bSequence.Length)
            throw new ArgumentException("Inconsistent length of sequences.");

        return Evaluate(ToDoubles(aSequence), ToDoubles(bSequence));
    }

    internal static double Evaluate(double[] aValues, double[] bValues)
    {
        if (aValues.Length != bValues.Length)
            throw new ArgumentException("Inconsistent length of sequences.");

        // Knight's algorithm: with the pairs sorted by a and then by b, the inversions left in b are the discordant pairs
        Array.Sort(aValues, bValues);

        // pairs that are tied in a, in b and in both (n1, n2 and n3 in the tau-b formula)
        var tiesA = TiedPairCount(aValues);
        long tiesBoth = 0;
        for (int start = 0; start < aValues.Length;)
        {
            var run = bValues.AsSpan(start, RunLength(aValues.AsSpan(start)));
            run.Sort();
            tiesBoth += TiedPairCount(run);
            start += run.Length;
        }

        var discordant = SortAndCountInversions(bValues, new double[bValues.Length / 2]);
        var tiesB = TiedPairCount(bValues);

        var n0 = PairCount(aValues.Length);
        var concordant = n0 - tiesA - tiesB + tiesBoth - discordant;

        // the denominator collapses when a sequence has no distinct pairs left, the coefficient is undefined then
        var denominator = double.Sqrt((double)(n0 - tiesA) * (n0 - tiesB));
        return denominator != 0 ? (concordant - discordant) / denominator : double.NaN;
    }

    private static long PairCount(int count)
        => (long)count * (count - 1) / 2;

    private static long TiedPairCount(ReadOnlySpan<double> sorted)
    {
        long count = 0;
        while (!sorted.IsEmpty)
        {
            var length = RunLength(sorted);
            count += PairCount(length);
            sorted = sorted[length..];
        }

        return count;
    }

    /// <summary> Count of the leading values equal to the first one. </summary>
    private static int RunLength(ReadOnlySpan<double> sorted)
    {
        var length = 1;
        // unlike the operator, the method takes NaN as equal to itself, which is how the sort orders it
        while (length < sorted.Length && sorted[length].Equals(sorted[0]))
            length++;

        return length;
    }

    /// <summary> Merge sort that counts the pairs it finds in the reverse order. </summary>
    private static long SortAndCountInversions(Span<double> values, Span<double> buffer)
    {
        if (values.Length < 2)
            return 0;

        var middle = values.Length / 2;
        var right = values[middle..];
        var inversions = SortAndCountInversions(values[..middle], buffer) + SortAndCountInversions(right, buffer);
        if (values[middle - 1].CompareTo(right[0]) <= 0)
            return inversions;

        var left = buffer[..middle];
        values[..middle].CopyTo(left);

        var target = 0;
        var rightIndex = 0;
        for (int leftIndex = 0; leftIndex < left.Length;)
        {
            if (rightIndex < right.Length && right[rightIndex].CompareTo(left[leftIndex]) < 0)
            {
                // the value precedes everything left in the left half
                inversions += left.Length - leftIndex;
                values[target++] = right[rightIndex++];
            }
            else
            {
                values[target++] = left[leftIndex++];
            }
        }

        return inversions;
    }

    private static double[] ToDoubles<N>(IEnumerable<N> sequence)
        where N : INumberBase<N>
    {
        if (sequence is ICollection<N> collection)
        {
            var buffer = new double[collection.Count];
            var index = 0;
            foreach (var value in sequence)
                buffer[index++] = double.CreateChecked(value);

            return buffer;
        }

        var list = new List<double>();
        foreach (var value in sequence)
            list.Add(double.CreateChecked(value));

        return list.ToArray();
    }

    private static double[] ToDoubles<N>(ReadOnlySpan<N> sequence)
        where N : INumberBase<N>
    {
        var buffer = new double[sequence.Length];
        for (int i = 0; i < sequence.Length; i++)
            buffer[i] = double.CreateChecked(sequence[i]);

        return buffer;
    }
}
