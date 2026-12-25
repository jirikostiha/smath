using Xunit;
using static System.Math;

namespace SMath.Functions1;

public class StumpffTests
{
    [Fact]
    public void ValuesAtZero()
    {
        Assert.Equal(0.5d, Stumpff2.Eval(0d));
        Assert.Equal(1d / 6d, Stumpff3.Eval(0d));
    }

    [Theory]
    [InlineData(1e-8d)]
    [InlineData(0.3d)]
    [InlineData(3.9d)]
    [InlineData(4.1d)]
    [InlineData(25d)]
    [InlineData(400d)]
    public void PositiveArgumentMatchesTheTrigonometricForm(double x)
    {
        double root = Sqrt(x);

        Assert.Equal((1d - Cos(root)) / x, Stumpff2.Eval(x), x < 1e-4d ? 6 : 12);
        Assert.Equal((root - Sin(root)) / (root * root * root), Stumpff3.Eval(x), x < 1e-4d ? 6 : 12);
    }

    [Theory]
    [InlineData(-1e-8d)]
    [InlineData(-0.3d)]
    [InlineData(-3.9d)]
    [InlineData(-4.1d)]
    [InlineData(-25d)]
    [InlineData(-400d)]
    public void NegativeArgumentMatchesTheHyperbolicForm(double x)
    {
        double root = Sqrt(-x);
        double scale = Cosh(root);

        Assert.Equal((Cosh(root) - 1d) / -x / scale, Stumpff2.Eval(x) / scale, x > -1e-4d ? 6 : 12);
        Assert.Equal((Sinh(root) - root) / (root * root * root) / scale, Stumpff3.Eval(x) / scale, x > -1e-4d ? 6 : 12);
    }

    [Theory]
    [InlineData(1e-10d)]
    [InlineData(-1e-10d)]
    public void SeriesKeepsThePrecisionCloseToZero(double x)
    {
        Assert.Equal(0.5d - x / 24d, Stumpff2.Eval(x), 15);
        Assert.Equal(1d / 6d - x / 120d, Stumpff3.Eval(x), 15);
    }

    [Theory]
    [InlineData(-30d)]
    [InlineData(-2d)]
    [InlineData(0.5d)]
    [InlineData(10d)]
    [InlineData(70d)]
    public void SatisfiesTheRecurrence(double x)
        // c0(x) = 1 - x * c2(x) = cos(sqrt(x)) or cosh(sqrt(-x)), the relation between neighbouring Stumpff functions
        => Assert.Equal(x >= 0d ? Cos(Sqrt(x)) : Cosh(Sqrt(-x)), 1d - x * Stumpff2.Eval(x), 10);

    [Fact]
    public void Contract()
    {
        Assert.False(Stumpff2.IsEven);
        Assert.False(Stumpff3.IsOdd);
        Assert.True(Stumpff2.IsContinuous);
        Assert.Equal((double.NegativeInfinity, double.PositiveInfinity), Stumpff3.Domain<double>());
        Assert.Equal((0d, double.PositiveInfinity), Stumpff2.Image<double>());
    }

    [Fact]
    public void WorksForFloat()
        => Assert.Equal(1f / 6f, Stumpff3.Eval(0f), 6);

    [Fact]
    public void IntermediateBeyondTheRange_KeepsTheValue()
    {
        Assert.Equal(0.5d, Stumpff2.Eval(double.Epsilon), 12);
        // sqrt(511225) is 715 and cosh(715) alone does not fit into double
        Assert.Equal(1d, Stumpff2.Eval(-511225d) / (Exp(700d) / 1022450d * Exp(15d)), 12);
        // c3(x) approaches 1/x
        Assert.Equal(1d, Stumpff3.Eval(1e206d) * 1e206d, 12);
        Assert.Equal(1f, Stumpff3.Eval(1e26f) * 1e26f, 6);
    }

    [Fact]
    public void Limits_AtInfinity()
    {
        Assert.Equal(0d, Stumpff2.Eval(double.PositiveInfinity));
        Assert.Equal(0d, Stumpff3.Eval(double.PositiveInfinity));
        Assert.Equal(double.PositiveInfinity, Stumpff2.Eval(double.NegativeInfinity));
        Assert.Equal(double.PositiveInfinity, Stumpff3.Eval(double.NegativeInfinity));
    }
}
