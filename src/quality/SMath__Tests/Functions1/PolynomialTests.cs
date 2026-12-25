using Xunit;

namespace SMath.Functions1;

public class PolynomialTests
{
    private static readonly double[] s_quadratic = [1d, -3d, 2d];

    [Fact]
    public void PlainTextFormula()
    {
        Assert.Equal("c0 + c1*x + c2*x^2 + ... + cn*x^n", Polynomial.PlainTextFormula);
    }

    [Theory]
    [InlineData(0d, 1d)]
    [InlineData(1d, 0d)]
    [InlineData(2d, 3d)]
    [InlineData(-1d, 6d)]
    public void Eval_Span(double x, double expected)
    {
        Assert.Equal(expected, Polynomial.Eval(x, new ReadOnlySpan<double>(s_quadratic)), 6);
    }

    [Theory]
    [InlineData(0d, 1d)]
    [InlineData(1d, 0d)]
    [InlineData(2d, 3d)]
    [InlineData(-1d, 6d)]
    public void Eval_Enumerable(double x, double expected)
    {
        Assert.Equal(expected, Polynomial.Eval(x, s_quadratic.AsEnumerable()), 6);
    }

    [Fact]
    public void Eval_NoCoefficients_IsZero()
    {
        Assert.Equal(0d, Polynomial.Eval<double>(3d, []));
    }

    [Fact]
    public void Eval_SingleCoefficient_IsConstant()
    {
        Assert.Equal(7d, Polynomial.Eval<double>(3d, [7d]));
    }

    [Theory]
    [InlineData(0d, -3d)]
    [InlineData(2d, 5d)]
    [InlineData(-1d, -7d)]
    public void DerivativeEval_Span(double x, double expected)
    {
        Assert.Equal(expected, Polynomial.DerivativeEval(x, new ReadOnlySpan<double>(s_quadratic)), 6);
    }

    [Theory]
    [InlineData(0d, -3d)]
    [InlineData(2d, 5d)]
    [InlineData(-1d, -7d)]
    public void DerivativeEval_Enumerable(double x, double expected)
    {
        Assert.Equal(expected, Polynomial.DerivativeEval(x, s_quadratic.AsEnumerable()), 6);
    }

    [Fact]
    public void Degree()
    {
        Assert.Equal(2, Polynomial.Degree(new ReadOnlySpan<double>(s_quadratic)));
        Assert.Equal(1, Polynomial.Degree<double>([1d, -3d, 0d]));
        Assert.Equal(-1, Polynomial.Degree<double>([0d, 0d]));
        Assert.Equal(-1, Polynomial.Degree<double>([]));
    }

    [Fact]
    public void DerivativeCoefficients()
    {
        Assert.Equal(new[] { -3d, 4d }, Polynomial.DerivativeCoefficients(new ReadOnlySpan<double>(s_quadratic)));
        Assert.Empty(Polynomial.DerivativeCoefficients<double>([5d]));
    }

    [Fact]
    public void Eval_MatchesPower2()
    {
        foreach (var x in new[] { -2.5d, 0d, 1.4d })
            Assert.Equal(Power2.Eval(x), Polynomial.Eval<double>(x, [0d, 0d, 1d]), 6);
    }

    [Fact]
    public void Eval_AtInfinity()
    {
        double[] linear = [1d, 2d];

        Assert.Equal(double.PositiveInfinity, Polynomial.Eval(double.PositiveInfinity, new ReadOnlySpan<double>(linear)));
        Assert.Equal(double.PositiveInfinity, Polynomial.Eval(double.PositiveInfinity, linear.AsEnumerable()));
        Assert.Equal(2d, Polynomial.DerivativeEval(double.PositiveInfinity, new ReadOnlySpan<double>(linear)));
        Assert.Equal(2d, Polynomial.DerivativeEval(double.PositiveInfinity, linear.AsEnumerable()));
    }

    [Fact]
    public void Eval_Enumerable_PowerBeyondTheRange_DoesNotOverflow()
    {
        // x^2 does not fit into decimal, the values do
        Assert.Equal(1_000_000_000_000_001m, Polynomial.Eval(1e15m, new[] { 1m, 1m }.AsEnumerable()));
        Assert.Equal(2_000_000_000_000_001m, Polynomial.DerivativeEval(1e15m, new[] { 1m, 1m, 1m }.AsEnumerable()));
    }

    [Fact]
    public void DerivativeEval_ConstantOrEmpty_IsZero()
    {
        Assert.Equal(0d, Polynomial.DerivativeEval<double>(3d, [7d]));
        Assert.Equal(0d, Polynomial.DerivativeEval<double>(3d, []));
    }

    [Fact]
    public void Eval_AtInfinity_SkipsZeroLeadingCoefficients()
    {
        double[] padded = [1d, 2d, 0d];

        Assert.Equal(double.PositiveInfinity, Polynomial.Eval(double.PositiveInfinity, new ReadOnlySpan<double>(padded)));
        Assert.Equal(2d, Polynomial.DerivativeEval(double.PositiveInfinity, new ReadOnlySpan<double>(padded)));
    }
}
