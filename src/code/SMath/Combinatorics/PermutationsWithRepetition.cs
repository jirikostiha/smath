using System.Numerics;

namespace SMath.Combinatorics;

/// <summary>
/// Permutations with repetition.
/// Order does matter, e.g. {a,b}: a, b, aa, ab, ba, bb.
/// </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Permutation#Permutations_with_repetition">Wikipedia</a></remarks>
public static class PermutationsWithRepetition
{
    /// <summary>Counts k-tuples drawn with repetition from <paramref name="n"/> elements.</summary>
    /// <remarks> n^k. </remarks>
    /// <exception cref="OverflowException"> The count does not fit into the type. </exception>
    public static NInt Count<NInt>(NInt n, NInt k)
        where NInt : IBinaryInteger<NInt>
        => !NInt.IsNegative(n) && !NInt.IsNegative(k) && (n > NInt.Zero || k == NInt.Zero)
            ? n.Pow(k)
            : NInt.Zero;

    /// <summary>
    /// Enumerate all k element index tuples drawn with repetition from [0, n),
    /// in lexicographic order.
    /// </summary>
    /// <remarks> Every tuple is a newly allocated array. </remarks>
    public static IEnumerable<NInt[]> Tuples<NInt>(NInt n, NInt k)
        where NInt : IBinaryInteger<NInt>
        => RepetitionTuples.Enumerate(n, k, ascending: false);
}
