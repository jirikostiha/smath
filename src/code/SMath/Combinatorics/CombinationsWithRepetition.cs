using System.Numerics;
using SMath.Expansions;

namespace SMath.Combinatorics;

/// <summary>
/// Combinations with repetition.
/// Order does not matter, e.g. {a,b}: a, b, aa, ab, bb.
/// </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Combination#Number_of_combinations_with_repetition">Wikipedia</a>
/// <a href="https://mathworld.wolfram.com/Multiset.html">Wolfram Mathworld</a>
/// </remarks>
public static class CombinationsWithRepetition
{
    /// <summary>Counts k-multisets drawn from <paramref name="n"/> elements.</summary>
    /// <remarks> C(n + k - 1, k). </remarks>
    /// <exception cref="OverflowException"> The count does not fit into the type. </exception>
    public static NInt Count<NInt>(NInt n, NInt k)
        where NInt : IBinaryInteger<NInt>
        => !NInt.IsNegative(n) && !NInt.IsNegative(k) && (n > NInt.Zero || k == NInt.Zero)
            ? (k == NInt.Zero ? NInt.One : BinomialCoefficient.Eval(checked(n - NInt.One + k), k))
            : NInt.Zero;

    /// <summary>
    /// Enumerate all k element index multisets drawn from [0, n), in lexicographic order.
    /// Indices within a multiset do not descend.
    /// </summary>
    /// <remarks> Every multiset is a newly allocated array. </remarks>
    public static IEnumerable<NInt[]> Tuples<NInt>(NInt n, NInt k)
        where NInt : IBinaryInteger<NInt>
        => RepetitionTuples.Enumerate(n, k, ascending: true);
}
