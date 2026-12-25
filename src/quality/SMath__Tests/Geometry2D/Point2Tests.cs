using Xunit;

namespace SMath.Geometry2D;

public class Point2Tests
{
    [Theory]
    [InlineData(0, 0, 1, 0, 1)]
    [InlineData(0, 0, 1, 1, 2)]
    [InlineData(1, 1, -1, -1, 4)]
    public void ManhattanDistance(double x1, double y1, double x2, double y2, double distance)
    {
        Assert.Equal(distance, Point2.ManhattanDistance((x1, y1), (x2, y2)));
        Assert.Equal(distance, Point2.ManhattanDistance((x2 - x1, y2 - y1)));
    }

    [Theory]
    [InlineData(0, 0, 1, 0, 1)]
    [InlineData(0, 0, 1, 1, 1)]
    [InlineData(1, 1, -1, -1, 2)]
    public void ChebyshevDistance(double x1, double y1, double x2, double y2, double distance)
    {
        Assert.Equal(distance, Point2.ChebyshevDistance((x1, y1), (x2, y2)));
        Assert.Equal(distance, Point2.ChebyshevDistance((x2 - x1, y2 - y1)));
    }

    [Theory]
    [InlineData(0, 0, 1, 0, 1, 1)]
    [InlineData(0, 0, 1, 1, 1, 2)]
    [InlineData(1, 1, -1, -1, 1, 4)]
    public void MinkowskiDistance(double x1, double y1, double x2, double y2, double r, double distance)
    {
        Assert.Equal(distance, Point2.MinkowskiDistance((x1, y1), (x2, y2), r));
        Assert.Equal(distance, Point2.MinkowskiDistance((x2 - x1, y2 - y1), r));
    }

    [Fact]
    public void CoordinatesAtManhattanDistance()
    {
        var coords = Point2.CoordinatesAtManhattanDistance((1, 1), 2).ToArray();

        Assert.Equal(8, coords.Length);
        Assert.Contains((1, -1), coords);
        Assert.Contains((2, 0), coords);
        Assert.Contains((3, 1), coords);
        Assert.Contains((2, 2), coords);
        Assert.Contains((1, 3), coords);
        Assert.Contains((0, 2), coords);
    }

    [Fact]
    public void CoordinatesAtManhattanDistanceWithBottomLimitSmallerThanDistance_OnlyHigherCoords()
    {
        var coords = Point2.CoordinatesAtManhattanDistance((1, 1), 2, (0, 0), (5, 5)).ToArray();

        Assert.Equal(6, coords.Length);
        Assert.Contains((2, 0), coords);
        Assert.Contains((3, 1), coords);
        Assert.Contains((2, 2), coords);
        Assert.Contains((1, 3), coords);
        Assert.Contains((0, 2), coords);
        Assert.Contains((0, 0), coords);
    }

    [Fact]
    public void CoordinatesAtManhattanDistanceWithLimitsSmallerThanDistance_FourCoords()
    {
        var coords = Point2.CoordinatesAtManhattanDistance((1, 1), 2, (0, 0), (2, 2)).ToArray();

        Assert.Equal(4, coords.Length);
        Assert.Contains((2, 0), coords);
        Assert.Contains((2, 2), coords);
        Assert.Contains((0, 2), coords);
        Assert.Contains((0, 0), coords);
    }

    [Fact]
    public void CoordinatesUpToManhattanDistance()
    {
        var coords = Point2.CoordinatesUpToManhattanDistance((1, 1), 2).ToArray();

        Assert.Equal(13, coords.Length);
    }

    [Fact]
    public void CoordinatesUpToManhattanDistanceWithLimits()
    {
        var coords = Point2.CoordinatesUpToManhattanDistance((1, 1), 2, (0, -1), (2, 2)).ToArray();

        Assert.Equal(10, coords.Length);
    }

    [Fact]
    public void CoordinatesUpToManhattanDistanceWithLimits_Square()
    {
        var coords = Point2.CoordinatesUpToManhattanDistance((1, 1), 2, (0, 0), (2, 2)).ToArray();

        Assert.Equal(9, coords.Length);
    }

    [Fact]
    public void CoordinatesAtChebyshevDistance()
    {
        var coords = Point2.CoordinatesAtChebyshevDistance((1, 1), 2).ToArray();

        Assert.Equal(16, coords.Length);
        Assert.Contains((-1, -1), coords);
        Assert.Contains((0, -1), coords);
        Assert.Contains((3, -1), coords);
        Assert.Contains((3, 0), coords);
        Assert.Contains((3, 1), coords);
        Assert.Contains((-1, 0), coords);
    }

    [Fact]
    public void CoordinatesAtChebyshevDistanceWithBottomLimitSmallerThanDistance_OnlyHigherCoords()
    {
        var coords = Point2.CoordinatesAtChebyshevDistance((1, 1), 2, (0, 0), (5, 5)).ToArray();

        Assert.Equal(7, coords.Length);
        Assert.Contains((3, 0), coords);
        Assert.Contains((0, 3), coords);
    }

    [Fact]
    public void CoordinatesAtChebyshevDistanceWithLimitsSmallerThanDistance_NoCoords()
    {
        var coords = Point2.CoordinatesAtChebyshevDistance((1, 1), 2, (0, 0), (2, 2)).ToArray();

        Assert.Empty(coords);
    }

    [Fact]
    public void CoordinatesUpToChebyshevDistance()
    {
        var coords = Point2.CoordinatesUpToChebyshevDistance((1, 1), 2).ToArray();

        Assert.Equal(25, coords.Length);
    }

    [Fact]
    public void CoordinatesAtChebyshevDistanceWithTopLimitSmallerThanDistance_KeepsCoordsOnTheLimit()
    {
        // Regression: the right edge was emitted up to 'y < min(maxY, topLimit.Y)'.
        // When the top edge itself is clipped away the exclusive bound dropped the
        // coordinate lying exactly on the top limit.
        var coords = Point2.CoordinatesAtChebyshevDistance((1, 1), 2, (0, 0), (5, 2)).ToArray();

        Assert.Equal(3, coords.Length);
        Assert.Contains((3, 0), coords);
        Assert.Contains((3, 1), coords);
        Assert.Contains((3, 2), coords);
    }

    [Theory]
    // Regression: every edge was guarded on one side of the limits only, so a ring
    // lying completely outside the box still emitted its out of bounds coordinates.
    [InlineData(1, 10)]  // above the top limit
    [InlineData(1, -10)] // below the bottom limit
    [InlineData(10, 1)]  // right of the top limit
    [InlineData(-10, 1)] // left of the bottom limit
    public void CoordinatesAtChebyshevDistanceWithCenterOutOfLimits_NoCoords(int centerX, int centerY)
    {
        var coords = Point2.CoordinatesAtChebyshevDistance((centerX, centerY), 1, (0, 0), (5, 5)).ToArray();

        Assert.Empty(coords);
    }

    [Fact]
    public void CoordinatesAtChebyshevDistanceWithLimitsWiderThanDistance_SameAsWithoutLimits()
    {
        var unlimited = Point2.CoordinatesAtChebyshevDistance((1, 1), 2).ToArray();
        var limited = Point2.CoordinatesAtChebyshevDistance((1, 1), 2, (-100, -100), (100, 100)).ToArray();

        Assert.Equal(unlimited, limited);
    }

    [Fact]
    public void CoordinatesUpToChebyshevDistanceWithLimits()
    {
        var coords = Point2.CoordinatesUpToChebyshevDistance((1, 1), 2, (0, -1), (2, 2)).ToArray();

        Assert.Equal(12, coords.Length);
    }

    [Fact]
    public void CoordinatesUpToChebyshevDistance_ZeroDistance_ContainsCenter()
    {
        // Regression: the guard was 'distance < 1', so the zero distance case
        // returned nothing although the center is documented to be included.
        Assert.Equal(new[] { (1, 1) }, Point2.CoordinatesUpToChebyshevDistance((1, 1), 0).ToArray());
        Assert.Equal(new[] { (1, 1) }, Point2.CoordinatesUpToChebyshevDistance((1, 1), 0, (0, 0), (2, 2)).ToArray());
    }

    [Fact]
    public void CoordinatesUpToChebyshevDistance_ZeroDistance_IsConsistentWithManhattan()
    {
        Assert.Equal(
            Point2.CoordinatesUpToManhattanDistance((1, 1), 0).ToArray(),
            Point2.CoordinatesUpToChebyshevDistance((1, 1), 0).ToArray());
    }

    [Fact]
    public void CoordinatesAtChebyshevDistance_IntoBuffer_MatchesTheEnumerableOverload()
    {
        const int distance = 2;
        var center = (1, 1);
        var buffer = new (int X, int Y)[Point2.ChebyshevRingCount(distance)];

        var count = Point2.CoordinatesAtChebyshevDistance(center, distance, buffer);

        Assert.Equal(buffer.Length, count);
        Assert.Equal(Point2.CoordinatesAtChebyshevDistance(center, distance).ToArray(), buffer[..count]);
    }

    [Fact]
    public void CoordinatesInChebyshevDistanceRange_IntoBuffer_MatchesTheEnumerableOverload()
    {
        var center = (1, 1);
        var buffer = new (int X, int Y)[Point2.ChebyshevSquareCount(3) - Point2.ChebyshevSquareCount(1)];

        var count = Point2.CoordinatesInChebyshevDistanceRange(center, 2, 3, buffer);

        Assert.Equal(buffer.Length, count);
        Assert.Equal(Point2.CoordinatesInChebyshevDistanceRange(center, 2, 3).ToArray(), buffer[..count]);
    }

    [Fact]
    public void CoordinatesChebyshev_IntoTooShortBuffer_Throws()
    {
        var buffer = new (int X, int Y)[2];
        Assert.Throws<System.ArgumentException>(() => Point2.CoordinatesAtChebyshevDistance((0, 0), 2, buffer));
        Assert.Throws<System.ArgumentException>(() => Point2.CoordinatesInChebyshevDistanceRange((0, 0), 1, 2, buffer));
    }

    [Fact]
    public void CoordinatesAtChebyshevDistance_UnsignedRingTouchingZero_Terminates()
    {
        // the descending loops wrapped around below zero and never ended for an unsigned type
        var center = (1u, 1u);

        Assert.Equal(8, Point2.CoordinatesAtChebyshevDistance(center, 1u).Take(100).Count());
        Assert.Equal(8, Point2.CoordinatesAtChebyshevDistance(center, 1u, (0u, 0u), (5u, 5u)).Take(100).Count());
        Assert.Equal(8, Point2.CoordinatesAtChebyshevDistance(center, 1u, new (uint X, uint Y)[8]));
    }

    [Fact]
    public void CoordinatesAtZeroDistance_AreTheCenter()
    {
        var center = (1, 2);
        var buffer = new (int X, int Y)[1];

        Assert.Equal([center], Point2.CoordinatesAtManhattanDistance(center, 0));
        Assert.Equal([center], Point2.CoordinatesAtChebyshevDistance(center, 0));
        Assert.Equal([center], Point2.CoordinatesAtChebyshevDistance(center, 0, (0, 0), (5, 5)));
        Assert.Empty(Point2.CoordinatesAtChebyshevDistance(center, 0, (2, 2), (5, 5)));
        Assert.Equal(1, Point2.CoordinatesAtManhattanDistance(center, 0, buffer));
        Assert.Equal(1, Point2.CoordinatesAtChebyshevDistance(center, 0, buffer));
        Assert.Equal([center], buffer);
    }

    [Fact]
    public void Distances_OfUnsignedNumbers_DoNotWrap()
    {
        Assert.Equal(5u, Point2.ManhattanDistance((1u, 5u), (3u, 2u)));
        Assert.Equal(3u, Point2.ChebyshevDistance((1u, 2u), (3u, 5u)));
    }

    [Fact]
    public void Counts_BeyondTheRange_Throw()
    {
        Assert.Throws<OverflowException>(() => Point2.ManhattanCircleCount(int.MaxValue / 2));
        Assert.Throws<OverflowException>(() => Point2.ManhattanDiskCount(40_000));
        Assert.Throws<OverflowException>(() => Point2.ChebyshevRingCount(int.MaxValue / 4));
        Assert.Throws<OverflowException>(() => Point2.ChebyshevSquareCount(40_000));
    }

    [Fact]
    public void Coordinates_IntoBuffer_OfCountBeyondTheirType_AreWritten()
    {
        // none of the counts fits into sbyte
        const sbyte distance = 40;
        (sbyte X, sbyte Y) center = (1, 2);
        var buffer = new (sbyte X, sbyte Y)[10_000];

        Assert.Equal(160, Point2.CoordinatesAtManhattanDistance(center, distance, buffer));
        Assert.Equal(3_281, Point2.CoordinatesUpToManhattanDistance(center, distance, buffer));
        Assert.Equal(3_280, Point2.CoordinatesInManhattanDistanceRange(center, (sbyte)1, distance, buffer));
        Assert.Equal(320, Point2.CoordinatesAtChebyshevDistance(center, distance, buffer));
        Assert.Equal(6_561, Point2.CoordinatesUpToChebyshevDistance(center, distance, buffer));
        Assert.Equal(6_560, Point2.CoordinatesInChebyshevDistanceRange(center, (sbyte)1, distance, buffer));
        Assert.Throws<ArgumentException>(() => Point2.CoordinatesUpToManhattanDistance(center, distance, new (sbyte X, sbyte Y)[3_280]));
        Assert.Throws<ArgumentException>(() => Point2.CoordinatesUpToChebyshevDistance((0L, 0L), long.MaxValue, new (long X, long Y)[1]));
    }

    [Fact]
    public void CoordinatesInChebyshevDistanceRange_OfUnsignedNumbersFromZero_FillsTheExactBuffer()
        => Assert.Equal(9, Point2.CoordinatesInChebyshevDistanceRange((5u, 5u), 0u, 1u, new (uint X, uint Y)[9]));
}
