using System.Numerics;
using SMath.Sequences;

namespace SMath.Series;

/// <summary>Geometric series, the partial sums of a geometric sequence.</summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Geometric_series">Wikipedia</a>
/// <a href="https://mathworld.wolfram.com/GeometricSeries.html">Wolfram Mathworld</a>
/// </remarks>
public static class GeometricSeries
{
    public static string PlainTextFormula => "s(n) = a(1) * (r^n - 1) / (r - 1)";

    /// <summary>Sum of the first <paramref name="n"/> terms of <see cref="GeometricSequence"/>.</summary>
    /// <remarks>
    /// Evaluated by doubling the count of summed terms, <c>s(2m) = s(m) * (1 + r^m)</c>. The closed form cancels for a
    /// ratio close to one, and its power overflows an integer number type although the sum still fits.
    /// </remarks>
    /// <exception cref="OverflowException"> The sum does not fit into the type. </exception>
    public static N Term<N>(N initial, N ratio, int n)
        where N : INumberBase<N>
    {
        // the powers of the ratio may leave the range of the type, the sum of zeros does not
        if (n <= 0 || N.IsZero(initial))
            return N.Zero;

        // sum of the first m powers of the ratio and the m-th power, m being the leading bits of n
        var sum = N.One;
        var power = ratio;
        for (int bit = int.Log2(n) - 1; bit >= 0; bit--)
        {
            var isOdd = ((n >> bit) & 1) == 1;

            sum = checked(sum * (N.One + power));
            if (isOdd)
                sum = checked((sum * ratio) + N.One);

            // the power behind the last step is not needed and could overflow
            if (bit > 0)
                power = checked(power * (isOdd ? power * ratio : power));
        }

        return checked(initial * sum);
    }

    /// <summary>Enumerate the first <paramref name="count"/> partial sums.</summary>
    public static IEnumerable<N> Terms<N>(N initial, N ratio, int count)
        where N : INumberBase<N>
    {
        for (int n = 1; n <= count; n++)
            yield return Term(initial, ratio, n);
    }

    /// <summary>
    /// Write the first <paramref name="count"/> partial sums into a destination buffer.
    /// Allocation free alternative to the enumerable overload.
    /// </summary>
    /// <returns> Count of written terms. </returns>
    /// <exception cref="ArgumentException"> Destination is too short. </exception>
    public static int Terms<N>(N initial, N ratio, int count, Span<N> destination)
        where N : INumberBase<N>
    {
        if (count <= 0)
            return 0;

        if (destination.Length < count)
            throw new ArgumentException("Destination is too short.", nameof(destination));

        for (int n = 1; n <= count; n++)
            destination[n - 1] = Term(initial, ratio, n);

        return count;
    }

    /// <summary>Sum of all terms of an infinite geometric series.</summary>
    /// <remarks> The series converges for an absolute value of the ratio lower than one only. </remarks>
    public static N Limit<N>(N initial, N ratio)
        where N : INumberBase<N>
        => initial / (N.One - ratio);
}
