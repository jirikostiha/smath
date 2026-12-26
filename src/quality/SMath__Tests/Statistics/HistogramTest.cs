namespace SMath.Statistics;

using System.Linq;
using Xunit;

public class HistogramTest
{
    [Fact]
    public void GetExclusive_ValueOnEdge()
    {
        var sequence = new[] { 0d };
        var bounds = new[] { 0d };

        var bins = Histogram.GetExclusive<double, int>(sequence.AsSpan(), bounds).ToArray();

        Assert.Equal(0, bins[0].Count);
        Assert.Equal(1, bins[1].Count);
    }

    [Fact]
    public void GetInclusive_ValueOnEdge()
    {
        var sequence = new[] { 0d };
        var bounds = new[] { 0d };

        var bins = Histogram.GetInclusive<double, int>(sequence.AsSpan(), bounds).ToArray();

        Assert.Equal(1, bins[0].Count);
        Assert.Equal(0, bins[1].Count);
    }

    [Fact]
    public void GetExclusive_SeveralValues()
    {
        var sequence = new[] { -3d, -2, -1, 0, 1, 2 };
        var bounds = new[] { -4d, -1, 1.5 };

        var bins = Histogram.GetExclusive<double, int>(sequence.AsSpan(), bounds).ToArray();

        Assert.Equal(0, bins[0].Count);
        Assert.Equal(2, bins[1].Count);
        Assert.Equal(3, bins[2].Count);
        Assert.Equal(1, bins[3].Count);
    }

    [Fact]
    public void Get_ManyBounds_FirstFittingBound()
    {
        var numbers = Enumerable.Range(0, 60).Select(x => x / 2d).ToArray();
        for (int count = 0; count < 20; count++)
            AssertFirstFittingBound(numbers, Enumerable.Range(3, count).Select(x => (double)x).ToArray());
    }

    [Theory]
    [InlineData(new[] { 3d, 1, 2, 5, 4 })]
    [InlineData(new[] { 2d, 2, 2 })]
    [InlineData(new[] { double.NaN, double.NaN, 1, double.NaN, 0, 3 })]
    [InlineData(new[] { 1d, double.PositiveInfinity, 2 })]
    public void Get_BoundsOutOfOrder_FirstFittingBound(double[] bounds)
        => AssertFirstFittingBound([double.NaN, double.NegativeInfinity, -0d, 0, 0.5, 1, 1.5, 2, 2.5, 3, 4, 5, 6, double.PositiveInfinity], bounds);

    [Fact]
    public void Get_CountOverType_Exception()
    {
        var numbers = new double[256];
        double[] bounds = [1];

        Assert.Throws<OverflowException>(() => Histogram.GetExclusive<double, byte>(numbers.AsSpan(), bounds));
        Assert.Throws<OverflowException>(() => Histogram.GetExclusive<double, byte>(numbers.ToList(), bounds));
        Assert.Throws<OverflowException>(() => Histogram.GetInclusive<double, byte>(numbers.AsSpan(), bounds));
        Assert.Throws<OverflowException>(() => Histogram.GetInclusive<double, byte>(numbers.ToList(), bounds));
    }

    private static void AssertFirstFittingBound(double[] numbers, double[] bounds)
    {
        var exclusive = Expected(numbers, bounds, (number, bound) => number < bound);
        var inclusive = Expected(numbers, bounds, (number, bound) => number <= bound);

        Assert.Equal(exclusive, Histogram.GetExclusive<double, int>(numbers.AsSpan(), bounds));
        Assert.Equal(exclusive, Histogram.GetExclusive<double, int>(numbers.ToList(), bounds));
        Assert.Equal(inclusive, Histogram.GetInclusive<double, int>(numbers.AsSpan(), bounds));
        Assert.Equal(inclusive, Histogram.GetInclusive<double, int>(numbers.ToList(), bounds));
    }

    private static (double Bound, int Count)[] Expected(double[] numbers, double[] bounds, Func<double, double, bool> fits)
    {
        var bins = bounds.Append(0d).Select(bound => (Bound: bound, Count: 0)).ToArray();
        foreach (var number in numbers)
        {
            var index = Array.FindIndex(bounds, bound => fits(number, bound));
            bins[index < 0 ? bounds.Length : index].Count++;
        }

        return bins;
    }
}
