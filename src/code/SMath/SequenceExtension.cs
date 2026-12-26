using System.Numerics;
using System.Runtime.CompilerServices;

namespace SMath;

/// <summary> Sequence operations shared by the functions of several sequences. </summary>
internal static class SequenceExtension
{
    /// <summary> Advance two enumerators of sequences which have to be of the same length. </summary>
    /// <returns> False when both sequences are at the end. </returns>
    /// <exception cref="ArgumentException"> One sequence ran out sooner than the other. </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool MoveNextWith<T>(this IEnumerator<T> enumerator, IEnumerator<T> other)
    {
        var moved = enumerator.MoveNext();
        if (moved != other.MoveNext())
            throw new ArgumentException("Inconsistent length of sequences.");

        return moved;
    }

    /// <summary> Convert a sequence to a new array, which the caller is free to reorder. </summary>
    public static double[] ToDoubles<N>(this IEnumerable<N> sequence)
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

    /// <inheritdoc cref="ToDoubles{N}(IEnumerable{N})"/>
    public static double[] ToDoubles<N>(this ReadOnlySpan<N> sequence)
        where N : INumberBase<N>
    {
        var buffer = new double[sequence.Length];
        for (int i = 0; i < sequence.Length; i++)
            buffer[i] = double.CreateChecked(sequence[i]);

        return buffer;
    }
}
