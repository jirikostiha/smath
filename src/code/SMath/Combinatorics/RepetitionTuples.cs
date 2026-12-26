using System.Numerics;

namespace SMath.Combinatorics;

/// <summary> Index tuples drawn with repetition, shared by the permutations and the combinations. </summary>
internal static class RepetitionTuples
{
    /// <summary> Enumerate all k element index tuples drawn with repetition from [0, n), in lexicographic order. </summary>
    /// <param name="n"> Count of elements to draw from. </param>
    /// <param name="k"> Count of drawn elements. </param>
    /// <param name="ascending"> Whether only the tuples whose indices do not descend are enumerated. </param>
    /// <remarks> Every tuple is a newly allocated array. </remarks>
    public static IEnumerable<NInt[]> Enumerate<NInt>(NInt n, NInt k, bool ascending)
        where NInt : IBinaryInteger<NInt>
    {
        if (k == NInt.Zero && !NInt.IsNegative(n))
        {
            yield return []; // the only selection of nothing
            yield break;
        }

        if (n <= NInt.Zero || k <= NInt.Zero)
            yield break;

        int size = int.CreateChecked(k);
        int lastIndex = int.CreateChecked(n) - 1;
        var indices = new int[size];

        while (true)
        {
            var tuple = new NInt[size];
            for (int i = 0; i < size; i++)
                tuple[i] = NInt.CreateChecked(indices[i]);

            yield return tuple;

            // odometer step, the rightmost index which has not reached its maximum yet
            int pivot = size - 1;
            while (pivot >= 0 && indices[pivot] == lastIndex)
                pivot--;

            if (pivot < 0)
                yield break;

            indices[pivot]++;
            int reset = ascending ? indices[pivot] : 0;
            for (int i = pivot + 1; i < size; i++)
                indices[i] = reset;
        }
    }
}
