using Xunit;

namespace SMath.Series;

public class GeometricSeriesTest
{
    [Theory]
    [InlineData(1, 2, 1, 1)]     // 1
    [InlineData(1, 2, 4, 15)]    // 1 + 2 + 4 + 8
    [InlineData(5, 1, 3, 15)]    // 5 + 5 + 5, the ratio of one
    [InlineData(8, 0.5, 4, 15)]  // 8 + 4 + 2 + 1
    [InlineData(1, -2, 3, 3)]    // 1 - 2 + 4
    [InlineData(1, 2, 0, 0)]     // empty sum
    [InlineData(1, 2, -1, 0)]    // empty sum
    public void Term(double initial, double ratio, int n, double result)
    {
        Assert.Equal(result, GeometricSeries.Term(initial, ratio, n));
    }

    [Fact]
    public void Term_OfIntegersIsExact()
    {
        Assert.Equal(1023, GeometricSeries.Term(1, 2, 10));
        Assert.Equal(3069, GeometricSeries.Term(3, 2, 10));
    }

    [Fact]
    public void Term_OfUnsignedIntegersDoesNotUnderflow()
    {
        Assert.Equal(1023u, GeometricSeries.Term(1u, 2u, 10));
    }

    [Fact]
    public void Term_MatchesSummedSequence()
    {
        for (int n = 1; n <= 10; n++)
        {
            Assert.Equal(
                Summation.Eval(Sequences.GeometricSequence.Terms(3d, 2d, n)),
                GeometricSeries.Term(3d, 2d, n));
        }
    }

    [Fact]
    public void Terms()
    {
        Assert.Equal(new double[] { 1, 3, 7, 15 }, GeometricSeries.Terms(1d, 2d, 4).ToArray());
        Assert.Equal(new double[] { 8, 12, 14, 15 }, GeometricSeries.Terms(8d, 0.5d, 4).ToArray());
    }

    [Fact]
    public void Terms_BufferMatchesEnumerable()
    {
        Span<double> buffer = stackalloc double[4];
        var count = GeometricSeries.Terms(1d, 2d, 4, buffer);

        Assert.Equal(4, count);
        Assert.Equal(GeometricSeries.Terms(1d, 2d, 4).ToArray(), buffer[..count].ToArray());
    }

    [Theory]
    [InlineData(1, 0.5, 2)]
    [InlineData(1, -0.5, 0.6666666666666666)]
    [InlineData(3, 0.25, 4)]
    public void Limit(double initial, double ratio, double result)
    {
        Assert.Equal(result, GeometricSeries.Limit(initial, ratio), 12);
    }

    [Fact]
    public void Term_PowerBeyondTheRange_DoesNotOverflow()
    {
        // 3^20 does not fit into int, the sum (3^20 - 1) / 2 does
        Assert.Equal(1743392200, GeometricSeries.Term(1, 3, 20));
    }

    [Fact]
    public void Term_RatioCloseToOne_KeepsItsPrecision()
    {
        // 10 + 45 * 1e-10 to first order, the closed form cancels to 10
        Assert.Equal(10.0000000045d, GeometricSeries.Term(1d, 1d + 1e-10, 10), 14);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(-3)]
    [InlineData(1)]
    [InlineData(0)]
    public void Term_OfIntegers_MatchesSummedSequence(int ratio)
    {
        for (int n = 1; n <= 19; n++)
        {
            Assert.Equal(
                Summation.Eval(Sequences.GeometricSequence.Terms(1, ratio, n)),
                GeometricSeries.Term(1, ratio, n));
        }
    }

    [Fact]
    public void Term_BeyondTheRange_Throws()
    {
        Assert.Equal(int.MaxValue, GeometricSeries.Term(1, 2, 31));
        Assert.Equal(0, GeometricSeries.Term(0, 2, 100));
        Assert.Throws<OverflowException>(() => GeometricSeries.Term(1, 2, 32));
    }
}
