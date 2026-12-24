using Xunit;

namespace SMath.Functions1;

public class ExponentialSaturationTests
{
    [Fact]
    public void Parity()
    {
        Assert.False(ExponentialSaturation.IsEven);
        Assert.False(ExponentialSaturation.IsOdd);
    }

    [Fact]
    public void IsContinuous()
    {
        Assert.True(ExponentialSaturation.IsContinuous);
    }

    [Fact]
    public void PlainTextFormula()
    {
        Assert.Equal("1 - e^(-x)", ExponentialSaturation.PlainTextFormula);
    }

    [Fact]
    public void Image_IsMinusInfinityToOne()
    {
        var image = ExponentialSaturation.Image<double>();
        Assert.Equal(double.NegativeInfinity, image.Min);
        Assert.Equal(1d, image.Max);
    }

    [Theory]
    [InlineData(0d, 0d)]
    [InlineData(1d, 0.632121d)]
    [InlineData(3d, 0.950213d)]
    [InlineData(double.PositiveInfinity, 1d)]
    public void Eval(double x, double expected)
    {
        Assert.Equal(expected, ExponentialSaturation.Eval(x), 6);
    }

    /// <summary> Written as 1 - e^(-x), a tiny x would cancel to zero; the share is x itself to first order. </summary>
    [Fact]
    public void Eval_TinyVariable_KeepsItsPrecision()
    {
        Assert.Equal(1e-20, ExponentialSaturation.Eval(1e-20), 1e-30);
    }

    [Fact]
    public void Eval_TimeAndTimeConstant_IsTheShareAfterThatManyTimeConstants()
    {
        Assert.Equal(ExponentialSaturation.Eval(2d), ExponentialSaturation.Eval(10d, 5d), 12);
        Assert.Equal(0d, ExponentialSaturation.Eval(10d, double.PositiveInfinity));
    }

    [Theory]
    [InlineData(0d, 1d)]
    [InlineData(1d, 0.367879d)]
    public void DerivativeEval(double x, double expected)
    {
        Assert.Equal(expected, ExponentialSaturation.DerivativeEval(x), 6);
    }
}
