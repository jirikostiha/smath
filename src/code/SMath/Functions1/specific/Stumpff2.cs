using System.Numerics;

namespace SMath.Functions1;

/// <summary>Stumpff function c2, C(z) in astrodynamics.</summary>
/// <remarks>
/// <c>c2(z) = (1 - cos(sqrt(z))) / z</c> for a positive z, <c>(cosh(sqrt(-z)) - 1) / -z</c> for a negative one and
/// <c>1/2</c> at zero; the series <c>sum (-z)^k / (2k + 2)!</c> everywhere. An entire function, it carries the universal
/// variable formulation of Kepler's problem across the elliptic, parabolic and hyperbolic case.
/// <a href="https://en.wikipedia.org/wiki/Stumpff_function">Wikipedia</a>
/// </remarks>
public class Stumpff2 : IMathFunction, ISingleDomain, ISingleImage
{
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
        => "(1 - cos(sqrt(x))) / x";

    /// <inheritdoc />
    public static (N Min, N Max) Domain<N>()
        where N : IFloatingPointIeee754<N>
        => (N.NegativeInfinity, N.PositiveInfinity);

    /// <inheritdoc />
    public static (N Min, N Max) NumberDomain<N>()
        where N : INumberBase<N>, IMinMaxValue<N>
        => (N.MinValue, N.MaxValue);

    /// <inheritdoc />
    /// <remarks> Zero at <c>x = (2 * pi * k)^2</c>, unbounded towards negative infinity. </remarks>
    public static (N Min, N Max) Image<N>()
        where N : IFloatingPointIeee754<N>
        => (N.Zero, N.PositiveInfinity);

    /// <inheritdoc />
    public static (N Min, N Max) NumberImage<N>()
        where N : INumberBase<N>, IMinMaxValue<N>
        => (N.Zero, N.MaxValue);

    /// <summary>Evaluates the function value.</summary>
    /// <remarks> Evaluated as <c>2 * (sin(sqrt(x)/2) / sqrt(x))^2</c> (sinh for a negative x), free of cancellation close to zero. </remarks>
    public static N Eval<N>(N x)
        where N : IFloatingPointIeee754<N>
    {
        if (N.IsZero(x))
            return N.One / N.CreateTruncating(2);

        if (N.IsInfinity(x))
            return x > N.Zero ? N.Zero : N.PositiveInfinity;

        var root = N.Sqrt(N.Abs(x));
        var half = root / N.CreateTruncating(2);

        // divided before squared, the square of the sine alone leaves the range of the type sooner than the result
        var ratio = (x > N.Zero ? N.Sin(half) : N.Sinh(half)) / root;
        return N.CreateTruncating(2) * ratio * ratio;
    }
}
