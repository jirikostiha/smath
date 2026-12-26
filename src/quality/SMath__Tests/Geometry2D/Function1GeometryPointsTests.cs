using Xunit;

namespace SMath.Geometry2D;

public class Function1GeometryPointsTests
{
    [Fact]
    public void FromCount_ProducesCorrectStepAndCount()
    {
        // identity function on [0, 10) split into 5 steps => step = (10-0)/5 = 2
        // expected x values: 0, 2, 4, 6, 8
        var points = Function1Geometry.Points
            .FromCount<double, int>(x => x, 0d, 10d, 5)
            .ToArray();

        Assert.Equal(5, points.Length);
        Assert.Equal(new[] { 0d, 2d, 4d, 6d, 8d }, points.Select(p => p.X));
        // y == x for identity function
        Assert.All(points, p => Assert.Equal(p.X, p.Y));
    }

    [Fact]
    public void FromCount_NonZeroFrom_UsesRangeNotFromOverCount()
    {
        // on [2, 6) with 2 steps => step = (6-2)/2 = 2 => x = 2, 4
        var points = Function1Geometry.Points
            .FromCount<double, int>(x => x, 2d, 6d, 2)
            .ToArray();

        Assert.Equal(2, points.Length);
        Assert.Equal(new[] { 2d, 4d }, points.Select(p => p.X));
    }

    [Theory]
    // Regression: a non positive step never advances past 'to', the enumeration
    // used to spin forever instead of yielding nothing.
    [InlineData(0d)]
    [InlineData(-1d)]
    public void FromStep_NonPositiveStep_IsEmpty(double xstep)
    {
        Assert.Empty(Function1Geometry.Points.FromStep<double>(x => x, 0d, 10d, xstep));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void FromCount_NonPositiveCount_IsEmpty(int count)
    {
        Assert.Empty(Function1Geometry.Points.FromCount<double, int>(x => x, 0d, 10d, count));
    }

    [Fact]
    public void FromStep_FromGreaterThanTo_IsEmpty()
    {
        Assert.Empty(Function1Geometry.Points.FromStep<double>(x => x, 10d, 0d, 1d));
    }

    [Theory]
    // Regression: the step was added repeatedly, ten times 0.1 is below 1 and an eleventh point appeared.
    [InlineData(10)]
    [InlineData(300)]
    public void FromCount_OfInexactStep_KeepsTheCount(int count)
    {
        var points = Function1Geometry.Points.FromCount<double, int>(x => x, 0d, 1d, count).ToArray();

        Assert.Equal(count, points.Length);
        Assert.Equal((count - 1d) / count, points[^1].X, 14);
    }

    [Theory]
    [InlineData(0d, 1d, 0.1d, 10)]
    [InlineData(0d, 100d, 0.1d, 1_000)]
    public void FromStep_OfInexactStep_DoesNotAccumulateItsError(double from, double to, double step, int count)
    {
        var points = Function1Geometry.Points.FromStep(x => x, from, to, step).ToArray();

        Assert.Equal(count, points.Length);
        Assert.Equal(to - step, points[^1].X, 12);
    }

    [Fact]
    public void FromStep_OfAWiderRangeThanTheType_KeepsTheCoordinates()
        => Assert.Equal([-100, 0], Function1Geometry.Points.FromStep<sbyte>(x => x, -100, 100, 100).Select(point => (int)point.X));
}
