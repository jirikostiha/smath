using System.Numerics;
using System.Runtime.CompilerServices;

namespace SMath;

public static class BinaryIntegerExtension
{
    /// <summary>Hamming distance of two numbers.</summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Hamming_distance">Wikipedia</a></remarks>
    public static N HammingDistanceTo<N>(this N number, N otherNumber)
        where N : IBinaryInteger<N>
        => N.PopCount(number ^ otherNumber);

    public static N ToGrayCode<N>(this N number)
        where N : IBinaryInteger<N>, IUnsignedNumber<N>
        => number ^ (number >> 1);

    public static N FromGrayCode<N>(this N gray)
        where N : IBinaryInteger<N>, IUnsignedNumber<N>
    {
        var result = gray;

        // prefix exclusive or, every step doubles the count of the bits folded into each one
        var bitCount = gray.GetByteCount() * 8;
        for (int shift = 1; shift < bitCount; shift <<= 1)
            result ^= result >> shift;

        return result;
    }

    /// <summary>Greatest common divisor of two numbers.</summary>
    /// <remarks>
    /// Shared by the formulas which reduce a fraction before multiplying it out.
    /// <a href="https://en.wikipedia.org/wiki/Euclidean_algorithm">Wikipedia</a>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N GreatestCommonDivisor<N>(this N number, N otherNumber)
        where N : IBinaryInteger<N>
    {
        while (otherNumber != N.Zero)
        {
            // the remainder of the minimum value by minus one overflows, by one it does not
            if (N.IsNegative(otherNumber))
                otherNumber = N.Zero - otherNumber;

            (number, otherNumber) = (otherNumber, number % otherNumber);
        }

        if (number < N.Zero)
        {
            var positive = N.Zero - number;
            return positive > N.Zero ? positive : number;
        }

        return number;
    }

    /// <summary>Raises <paramref name="number"/> to a non negative integer power <paramref name="exp"/>.</summary>
    /// <remarks>
    /// Evaluated by squaring, so the count of multiplications is logarithmic in the exponent.
    /// <a href="https://en.wikipedia.org/wiki/Exponentiation_by_squaring">Wikipedia</a>
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException"> Exponent is negative. </exception>
    /// <exception cref="OverflowException"> The power does not fit into the type. </exception>
    public static N Pow<N>(this N number, N exp)
        where N : IBinaryInteger<N>
    {
        if (N.IsNegative(exp))
            throw new ArgumentOutOfRangeException(nameof(exp), "Exponent cannot be negative.");

        var product = N.One;
        var factor = number;
        while (exp > N.Zero)
        {
            if (N.IsOddInteger(exp))
                product = checked(product * factor);

            exp >>= 1;
            if (exp > N.Zero)
                factor = checked(factor * factor);
        }

        return product;
    }
}
