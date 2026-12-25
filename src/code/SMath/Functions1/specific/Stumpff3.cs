using System.Numerics;

namespace SMath.Functions1;

/// <summary>Stumpff function c3, S(z) in astrodynamics.</summary>
/// <remarks>
/// <c>c3(z) = (sqrt(z) - sin(sqrt(z))) / sqrt(z)^3</c> for a positive z, <c>(sinh(sqrt(-z)) - sqrt(-z)) / sqrt(-z)^3</c>
/// for a negative one and <c>1/6</c> at zero; the series <c>sum (-z)^k / (2k + 3)!</c> everywhere. An entire function, it
/// carries the universal variable formulation of Kepler's problem across the elliptic, parabolic and hyperbolic case.
/// <a href="https://en.wikipedia.org/wiki/Stumpff_function">Wikipedia</a>
/// </remarks>
public class Stumpff3 : IMathFunction, ISingleDomain, ISingleImage
{
    // below this magnitude the closed form cancels, the series converges fast and without cancellation
    private const double SeriesLimit = 4d;

    private const int MaxTerms = 64;

    /// <inheritdoc />
    public static bool IsEven
        => false;

    /// <inheritdoc />
    public static bool IsOdd
        => false;

    /// <inheritdoc />
    public static bool IsContinuous
        => true;

    /// <inheritdoc />
    public static string PlainTextFormula
        => "(sqrt(x) - sin(sqrt(x))) / sqrt(x)^3";

    /// <inheritdoc />
    public static (N Min, N Max) Domain<N>()
        where N : IFloatingPointIeee754<N>
        => (N.NegativeInfinity, N.PositiveInfinity);

    /// <inheritdoc />
    public static (N Min, N Max) NumberDomain<N>()
        where N : INumberBase<N>, IMinMaxValue<N>
        => (N.MinValue, N.MaxValue);

    /// <inheritdoc />
    /// <remarks> Positive everywhere, approaching zero towards positive infinity and unbounded towards negative infinity. </remarks>
    public static (N Min, N Max) Image<N>()
        where N : IFloatingPointIeee754<N>
        => (N.Zero, N.PositiveInfinity);

    /// <inheritdoc />
    public static (N Min, N Max) NumberImage<N>()
        where N : INumberBase<N>, IMinMaxValue<N>
        => (N.Zero, N.MaxValue);

    /// <summary>Evaluates the function value.</summary>
    /// <remarks> By the series close to zero, by the closed form elsewhere. </remarks>
    public static N Eval<N>(N x)
        where N : IFloatingPointIeee754<N>
    {
        if (N.Abs(x) < N.CreateTruncating(SeriesLimit))
            return Series(x);

        if (N.IsInfinity(x))
            return x > N.Zero ? N.Zero : N.PositiveInfinity;

        var root = N.Sqrt(N.Abs(x));
        var difference = x > N.Zero ? root - N.Sin(root) : N.Sinh(root) - root;

        // divided in two steps, the cube of the root overflows sooner than the argument
        return difference / root / N.Abs(x);
    }

    private static N Series<N>(N x)
        where N : IFloatingPointIeee754<N>
    {
        var term = N.One / N.CreateTruncating(6);
        var sum = term;
        for (int k = 1; k < MaxTerms; k++)
        {
            // (-x)^k / (2k + 3)! from the previous term
            term *= -x / (N.CreateTruncating(2 * k + 2) * N.CreateTruncating(2 * k + 3));
            var next = sum + term;
            if (next == sum)
                break;

            sum = next;
        }

        return sum;
    }
}
