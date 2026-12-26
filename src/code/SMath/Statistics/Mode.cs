using System.Numerics;
using System.Runtime.InteropServices;

namespace SMath.Statistics;

/// <summary>Mode.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Mode_(statistics)">Wikipedia</a></remarks>
public static class Mode
{
    public static IEnumerable<N> Eval<N>(IEnumerable<N> numbers)
        where N : INumberBase<N>
    {
        var counts = new Dictionary<N, int>();
        int maxCount = 0;

        foreach (var value in numbers)
            CountOccurrence(counts, value, ref maxCount);

        foreach (var pair in counts)
        {
            if (pair.Value == maxCount)
                yield return pair.Key;
        }
    }

    public static IEnumerable<N> Eval<N>(ReadOnlySpan<N> numbers)
        where N : INumberBase<N>
    {
        if (numbers.Length == 0) return Array.Empty<N>();

        var counts = new Dictionary<N, int>();
        int maxCount = 0;

        foreach (var value in numbers)
            CountOccurrence(counts, value, ref maxCount);

        var result = new List<N>();
        foreach (var pair in counts)
        {
            if (pair.Value == maxCount)
                result.Add(pair.Key);
        }

        return result;
    }

    private static void CountOccurrence<N>(Dictionary<N, int> counts, N value, ref int maxCount)
        where N : INumberBase<N>
    {
        // one hash lookup instead of the read and the write of a TryGetValue pair
        ref var count = ref CollectionsMarshal.GetValueRefOrAddDefault(counts, value, out _);
        count++;
        if (count > maxCount)
            maxCount = count;
    }
}
