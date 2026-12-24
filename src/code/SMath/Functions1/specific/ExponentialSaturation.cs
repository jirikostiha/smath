using System.Numerics;

namespace SMath.Functions1;

/// <summary>
/// Exponential saturation, <c>1 - e^(-x)</c>: the share of the way to its target that a quantity relaxing exponentially
/// covers after <c>x</c> time constants, such as a charging capacitor or a body cooling towards its surroundings.
/// </summary>
/// <remarks>
/// It is evaluated as <c>tanh(x/2) (1 + e^(-x))</c>, which equals it, so a small <c>x</c> keeps its precision instead of
/// cancelling against one; .NET computes <c>ExpM1</c> as <c>Exp(x) - 1</c>, which cancels.
/// <a href="https://en.wikipedia.org/wiki/Exponential_decay">Wikipedia</a>
/// </remarks>
public class ExponentialSaturation : IMathFunction, ISingleDomain, ISingleImage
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
        => "1 - e^(-x)";

    /// <inheritdoc />
    public static (N Min, N Max) Domain<N>()
        where N : IFloatingPointIeee754<N>
        => (N.NegativeInfinity, N.PositiveInfinity);

    /// <inheritdoc />
    public static (N Min, N Max) NumberDomain<N>()
        where N : INumberBase<N>, IMinMaxValue<N>
        => (N.MinValue, N.MaxValue);

    /// <inheritdoc />
    public static (N Min, N Max) Image<N>()
        where N : IFloatingPointIeee754<N>
        => (N.NegativeInfinity, N.One);

    /// <inheritdoc />
    public static (N Min, N Max) NumberImage<N>()
        where N : INumberBase<N>, IMinMaxValue<N>
        => (N.MinValue, N.One);

    /// <summary> Evaluates the function value. </summary>
    /// <param name="x"> Variable, the elapsed time in time constants. </param>
    public static N Eval<N>(N x)
        where N : IExponentialFunctions<N>, IHyperbolicFunctions<N>
        => N.Tanh(x / (N.One + N.One)) * (N.One + N.Exp(-x));

    /// <summary> Evaluates the share covered after <paramref name="time"/> by a relaxation of <paramref name="timeConstant"/>. </summary>
    /// <param name="time"> Elapsed time. </param>
    /// <param name="timeConstant"> Time constant of the relaxation, in the units of the time; infinity gives zero. </param>
    public static N Eval<N>(N time, N timeConstant)
        where N : IExponentialFunctions<N>, IHyperbolicFunctions<N>
        => Eval(time / timeConstant);

    /// <summary> Evaluates the derivative, <c>e^(-x)</c>. </summary>
    /// <param name="x"> Variable. </param>
    public static N DerivativeEval<N>(N x)
        where N : IExponentialFunctions<N>
        => N.Exp(-x);
}
