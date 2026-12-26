using Xunit;

namespace SMath.Geometry3D;

public class Point3CoordinatesTests
{
    private static readonly (int X, int Y, int Z) s_center = (1, 1, 1);

    /// <summary> All coordinates of a box around the center, the reference the generators are checked against. </summary>
    private static IEnumerable<(int X, int Y, int Z)> Box((int X, int Y, int Z) center, int reach)
    {
        for (var x = center.X - reach; x <= center.X + reach; x++)
        {
            for (var y = center.Y - reach; y <= center.Y + reach; y++)
            {
                for (var z = center.Z - reach; z <= center.Z + reach; z++)
                    yield return (x, y, z);
            }
        }
    }

    private static (int X, int Y, int Z)[] Sorted(IEnumerable<(int X, int Y, int Z)> coordinates)
        => coordinates.OrderBy(c => c.X).ThenBy(c => c.Y).ThenBy(c => c.Z).ToArray();

    private static bool Within((int X, int Y, int Z) c, (int X, int Y, int Z) bottom, (int X, int Y, int Z) top)
        => c.X >= bottom.X && c.X <= top.X
        && c.Y >= bottom.Y && c.Y <= top.Y
        && c.Z >= bottom.Z && c.Z <= top.Z;

    [Fact]
    public void CoordinatesAtManhattanDistance_OfOne_AreTheAxialNeighbors()
    {
        var coords = Point3.CoordinatesAtManhattanDistance(s_center, 1).ToArray();

        Assert.Equal(6, coords.Length);
        Assert.Equal(Sorted(Point3.AxialNeighbors(s_center)), Sorted(coords));
    }

    [Fact]
    public void CoordinatesAtManhattanDistance_FormsTheOctahedronSurface()
    {
        var coords = Point3.CoordinatesAtManhattanDistance(s_center, 2).ToArray();

        Assert.Equal(18, coords.Length);
        Assert.Equal(coords.Length, coords.Distinct().Count());
        Assert.Equal(
            Sorted(Box(s_center, 2).Where(c => Point3.ManhattanDistance(c, s_center) == 2)),
            Sorted(coords));
    }

    [Fact]
    public void CoordinatesAtManhattanDistance_OfNegativeDistance_IsEmpty()
    {
        Assert.Empty(Point3.CoordinatesAtManhattanDistance(s_center, -1));
        Assert.Empty(Point3.CoordinatesAtManhattanDistance(s_center, -1, (-5, -5, -5), (5, 5, 5)));
    }

    [Fact]
    public void CoordinatesAtManhattanDistance_OfZeroDistance_IsTheCenter()
    {
        var buffer = new (int X, int Y, int Z)[1];

        Assert.Equal([s_center], Point3.CoordinatesAtManhattanDistance(s_center, 0));
        Assert.Equal([s_center], Point3.CoordinatesAtManhattanDistance(s_center, 0, (-5, -5, -5), (5, 5, 5)));
        Assert.Empty(Point3.CoordinatesAtManhattanDistance(s_center, 0, (2, 2, 2), (5, 5, 5)));
        Assert.Equal(1, Point3.CoordinatesAtManhattanDistance(s_center, 0, buffer));
        Assert.Equal([s_center], buffer);
    }

    [Fact]
    public void CoordinatesAtManhattanDistanceWithLimits_KeepsOnlyCoordinatesInBounds()
    {
        var bottom = (0, 0, 0);
        var top = (5, 5, 5);

        var coords = Point3.CoordinatesAtManhattanDistance(s_center, 2, bottom, top).ToArray();

        Assert.Equal(
            Sorted(Box(s_center, 2).Where(c => Point3.ManhattanDistance(c, s_center) == 2 && Within(c, bottom, top))),
            Sorted(coords));
    }

    [Fact]
    public void CoordinatesAtManhattanDistanceWithLimitsWiderThanDistance_SameAsWithoutLimits()
    {
        var unlimited = Point3.CoordinatesAtManhattanDistance(s_center, 3).ToArray();
        var limited = Point3.CoordinatesAtManhattanDistance(s_center, 3, (-100, -100, -100), (100, 100, 100)).ToArray();

        Assert.Equal(unlimited, limited);
    }

    [Fact]
    public void CoordinatesUpToManhattanDistance_FormsTheSolidOctahedron()
    {
        var coords = Point3.CoordinatesUpToManhattanDistance(s_center, 2).ToArray();

        Assert.Equal(25, coords.Length);
        Assert.Equal(coords.Length, coords.Distinct().Count());
        Assert.Equal(
            Sorted(Box(s_center, 2).Where(c => Point3.ManhattanDistance(c, s_center) <= 2)),
            Sorted(coords));
    }

    [Fact]
    public void CoordinatesUpToManhattanDistance_ZeroDistance_ContainsCenterOnly()
    {
        Assert.Equal(new[] { s_center }, Point3.CoordinatesUpToManhattanDistance(s_center, 0).ToArray());
        Assert.Equal(new[] { s_center }, Point3.CoordinatesUpToManhattanDistance(s_center, 0, (0, 0, 0), (2, 2, 2)).ToArray());
        Assert.Empty(Point3.CoordinatesUpToManhattanDistance(s_center, -1));
    }

    [Fact]
    public void CoordinatesUpToManhattanDistanceWithLimits_KeepsOnlyCoordinatesInBounds()
    {
        var bottom = (0, -1, 0);
        var top = (2, 2, 1);

        var coords = Point3.CoordinatesUpToManhattanDistance(s_center, 2, bottom, top).ToArray();

        Assert.Equal(
            Sorted(Box(s_center, 2).Where(c => Point3.ManhattanDistance(c, s_center) <= 2 && Within(c, bottom, top))),
            Sorted(coords));
    }

    [Fact]
    public void CoordinatesInManhattanDistanceRange_IsTheDifferenceOfTwoBalls()
    {
        var coords = Point3.CoordinatesInManhattanDistanceRange(s_center, 2, 3).ToArray();

        Assert.Equal(coords.Length, coords.Distinct().Count());
        Assert.Equal(
            Sorted(Box(s_center, 3).Where(c =>
            {
                var distance = Point3.ManhattanDistance(c, s_center);
                return distance >= 2 && distance <= 3;
            })),
            Sorted(coords));
    }

    [Fact]
    public void CoordinatesInManhattanDistanceRange_NegativeMinimum_IsClampedToZero()
    {
        Assert.Equal(
            Sorted(Point3.CoordinatesUpToManhattanDistance(s_center, 2)),
            Sorted(Point3.CoordinatesInManhattanDistanceRange(s_center, -3, 2)));
    }

    [Fact]
    public void CoordinatesInManhattanDistanceRange_MaximumBelowMinimum_IsEmpty()
    {
        Assert.Empty(Point3.CoordinatesInManhattanDistanceRange(s_center, 3, 2));
        Assert.Empty(Point3.CoordinatesInManhattanDistanceRange(s_center, 3, 2, (0, 0, 0), (5, 5, 5)));
    }

    [Fact]
    public void CoordinatesInManhattanDistanceRangeWithLimits_KeepsOnlyCoordinatesInBounds()
    {
        var bottom = (0, 0, 0);
        var top = (3, 3, 2);

        var coords = Point3.CoordinatesInManhattanDistanceRange(s_center, 1, 3, bottom, top).ToArray();

        Assert.Equal(
            Sorted(Box(s_center, 3).Where(c =>
            {
                var distance = Point3.ManhattanDistance(c, s_center);
                return distance >= 1 && distance <= 3 && Within(c, bottom, top);
            })),
            Sorted(coords));
    }

    [Fact]
    public void CoordinatesAtChebyshevDistance_FormsTheCubeSurface()
    {
        var coords = Point3.CoordinatesAtChebyshevDistance(s_center, 2).ToArray();

        Assert.Equal(98, coords.Length); // 5^3 - 3^3
        Assert.Equal(coords.Length, coords.Distinct().Count());
        Assert.Equal(
            Sorted(Box(s_center, 2).Where(c => Point3.ChebyshevDistance(c, s_center) == 2)),
            Sorted(coords));
    }

    [Fact]
    public void CoordinatesAtChebyshevDistance_OfNegativeDistance_IsEmpty()
    {
        Assert.Empty(Point3.CoordinatesAtChebyshevDistance(s_center, -1));
        Assert.Empty(Point3.CoordinatesAtChebyshevDistance(s_center, -1, (-5, -5, -5), (5, 5, 5)));
    }

    [Fact]
    public void CoordinatesAtChebyshevDistance_OfZeroDistance_IsTheCenter()
    {
        var buffer = new (int X, int Y, int Z)[1];

        Assert.Equal([s_center], Point3.CoordinatesAtChebyshevDistance(s_center, 0));
        Assert.Equal([s_center], Point3.CoordinatesAtChebyshevDistance(s_center, 0, (-5, -5, -5), (5, 5, 5)));
        Assert.Empty(Point3.CoordinatesAtChebyshevDistance(s_center, 0, (2, 2, 2), (5, 5, 5)));
        Assert.Equal(1, Point3.CoordinatesAtChebyshevDistance(s_center, 0, buffer));
        Assert.Equal([s_center], buffer);
    }

    [Fact]
    public void CoordinatesAtChebyshevDistanceWithLimits_KeepsOnlyCoordinatesInBounds()
    {
        var bottom = (0, 0, 0);
        var top = (5, 5, 2);

        var coords = Point3.CoordinatesAtChebyshevDistance(s_center, 2, bottom, top).ToArray();

        Assert.Equal(coords.Length, coords.Distinct().Count());
        Assert.Equal(
            Sorted(Box(s_center, 2).Where(c => Point3.ChebyshevDistance(c, s_center) == 2 && Within(c, bottom, top))),
            Sorted(coords));
    }

    [Theory]
    [InlineData(-3, 2, 2)]
    [InlineData(2, 9, 2)]
    [InlineData(2, 2, -4)]
    public void CoordinatesAtChebyshevDistanceWithCenterOutOfLimits_NoCoords(int centerX, int centerY, int centerZ)
    {
        var coords = Point3.CoordinatesAtChebyshevDistance((centerX, centerY, centerZ), 1, (0, 0, 0), (5, 5, 5)).ToArray();

        Assert.Empty(coords);
    }

    [Fact]
    public void CoordinatesAtChebyshevDistanceWithLimitsWiderThanDistance_SameAsWithoutLimits()
    {
        var unlimited = Point3.CoordinatesAtChebyshevDistance(s_center, 2).ToArray();
        var limited = Point3.CoordinatesAtChebyshevDistance(s_center, 2, (-100, -100, -100), (100, 100, 100)).ToArray();

        Assert.Equal(unlimited, limited);
    }

    [Fact]
    public void CoordinatesUpToChebyshevDistance_FormsTheSolidCube()
    {
        var coords = Point3.CoordinatesUpToChebyshevDistance(s_center, 2).ToArray();

        Assert.Equal(125, coords.Length);
        Assert.Equal(coords.Length, coords.Distinct().Count());
        Assert.Equal(Sorted(Box(s_center, 2)), Sorted(coords));
    }

    [Fact]
    public void CoordinatesUpToChebyshevDistance_ZeroDistance_ContainsCenter()
    {
        Assert.Equal(new[] { s_center }, Point3.CoordinatesUpToChebyshevDistance(s_center, 0).ToArray());
        Assert.Equal(new[] { s_center }, Point3.CoordinatesUpToChebyshevDistance(s_center, 0, (0, 0, 0), (2, 2, 2)).ToArray());
        Assert.Empty(Point3.CoordinatesUpToChebyshevDistance(s_center, -1));
    }

    [Fact]
    public void CoordinatesUpToChebyshevDistance_ZeroDistance_IsConsistentWithManhattan()
    {
        Assert.Equal(
            Point3.CoordinatesUpToManhattanDistance(s_center, 0).ToArray(),
            Point3.CoordinatesUpToChebyshevDistance(s_center, 0).ToArray());
    }

    [Fact]
    public void CoordinatesUpToChebyshevDistanceWithLimits_KeepsOnlyCoordinatesInBounds()
    {
        var bottom = (0, -1, 0);
        var top = (2, 2, 1);

        var coords = Point3.CoordinatesUpToChebyshevDistance(s_center, 2, bottom, top).ToArray();

        Assert.Equal(
            Sorted(Box(s_center, 2).Where(c => Within(c, bottom, top))),
            Sorted(coords));
    }

    [Fact]
    public void CoordinatesInChebyshevDistanceRange_IsTheDifferenceOfTwoCubes()
    {
        var coords = Point3.CoordinatesInChebyshevDistanceRange(s_center, 2, 3).ToArray();

        Assert.Equal(coords.Length, coords.Distinct().Count());
        Assert.Equal(
            Sorted(Box(s_center, 3).Where(c =>
            {
                var distance = Point3.ChebyshevDistance(c, s_center);
                return distance >= 2 && distance <= 3;
            })),
            Sorted(coords));
    }

    [Fact]
    public void CoordinatesInChebyshevDistanceRange_MaximumBelowMinimum_IsEmpty()
    {
        Assert.Empty(Point3.CoordinatesInChebyshevDistanceRange(s_center, 3, 2));
        Assert.Empty(Point3.CoordinatesInChebyshevDistanceRange(s_center, 3, 2, (0, 0, 0), (5, 5, 5)));
    }

    [Fact]
    public void CoordinatesInChebyshevDistanceRangeWithLimits_KeepsOnlyCoordinatesInBounds()
    {
        var bottom = (0, 0, 0);
        var top = (3, 3, 2);

        var coords = Point3.CoordinatesInChebyshevDistanceRange(s_center, 1, 3, bottom, top).ToArray();

        Assert.Equal(
            Sorted(Box(s_center, 3).Where(c =>
            {
                var distance = Point3.ChebyshevDistance(c, s_center);
                return distance >= 1 && distance <= 3 && Within(c, bottom, top);
            })),
            Sorted(coords));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 6)]
    [InlineData(2, 18)]
    [InlineData(3, 38)]
    public void ManhattanSphereCount(int distance, int count)
    {
        Assert.Equal(count, Point3.ManhattanSphereCount(distance));

        if (distance >= 1)
            Assert.Equal(count, Point3.CoordinatesAtManhattanDistance(s_center, distance).Count());
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 7)]
    [InlineData(2, 25)]
    [InlineData(3, 63)]
    public void ManhattanBallCount(int distance, int count)
    {
        Assert.Equal(count, Point3.ManhattanBallCount(distance));
        Assert.Equal(count, Point3.CoordinatesUpToManhattanDistance(s_center, distance).Count());
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 26)]
    [InlineData(2, 98)]
    [InlineData(3, 218)]
    public void ChebyshevShellCount(int distance, int count)
    {
        Assert.Equal(count, Point3.ChebyshevShellCount(distance));

        if (distance >= 1)
            Assert.Equal(count, Point3.CoordinatesAtChebyshevDistance(s_center, distance).Count());
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 27)]
    [InlineData(2, 125)]
    [InlineData(3, 343)]
    public void ChebyshevCubeCount(int distance, int count)
    {
        Assert.Equal(count, Point3.ChebyshevCubeCount(distance));
        Assert.Equal(count, Point3.CoordinatesUpToChebyshevDistance(s_center, distance).Count());
    }

    [Fact]
    public void CoordinatesAtManhattanDistance_IntoBuffer_MatchesTheEnumerableOverload()
    {
        const int distance = 3;
        var buffer = new (int X, int Y, int Z)[Point3.ManhattanSphereCount(distance)];

        var count = Point3.CoordinatesAtManhattanDistance(s_center, distance, buffer);

        Assert.Equal(buffer.Length, count);
        Assert.Equal(Point3.CoordinatesAtManhattanDistance(s_center, distance).ToArray(), buffer[..count]);
    }

    [Fact]
    public void CoordinatesUpToManhattanDistance_IntoBuffer_MatchesTheEnumerableOverload()
    {
        const int distance = 3;
        var buffer = new (int X, int Y, int Z)[Point3.ManhattanBallCount(distance)];

        var count = Point3.CoordinatesUpToManhattanDistance(s_center, distance, buffer);

        Assert.Equal(buffer.Length, count);
        Assert.Equal(Point3.CoordinatesUpToManhattanDistance(s_center, distance).ToArray(), buffer[..count]);
    }

    [Fact]
    public void CoordinatesUpToManhattanDistanceWithLimits_IntoBuffer_MatchesTheEnumerableOverload()
    {
        const int distance = 3;
        var bottom = (0, 0, 0);
        var top = (3, 3, 2);
        var buffer = new (int X, int Y, int Z)[Point3.ManhattanBallCount(distance)];

        var count = Point3.CoordinatesUpToManhattanDistance(s_center, distance, bottom, top, buffer);

        Assert.Equal(
            Point3.CoordinatesUpToManhattanDistance(s_center, distance, bottom, top).ToArray(),
            buffer[..count]);
    }

    [Fact]
    public void CoordinatesInManhattanDistanceRange_IntoBuffer_MatchesTheEnumerableOverload()
    {
        var buffer = new (int X, int Y, int Z)[Point3.ManhattanBallCount(3)];

        var count = Point3.CoordinatesInManhattanDistanceRange(s_center, 2, 3, buffer);

        Assert.Equal(
            Point3.CoordinatesInManhattanDistanceRange(s_center, 2, 3).ToArray(),
            buffer[..count]);
    }

    [Fact]
    public void CoordinatesUpToChebyshevDistance_IntoBuffer_MatchesTheEnumerableOverload()
    {
        const int distance = 2;
        var buffer = new (int X, int Y, int Z)[Point3.ChebyshevCubeCount(distance)];

        var count = Point3.CoordinatesUpToChebyshevDistance(s_center, distance, buffer);

        Assert.Equal(buffer.Length, count);
        Assert.Equal(Point3.CoordinatesUpToChebyshevDistance(s_center, distance).ToArray(), buffer[..count]);
    }

    [Fact]
    public void CoordinatesAtChebyshevDistance_IntoBuffer_MatchesTheEnumerableOverload()
    {
        const int distance = 2;
        var buffer = new (int X, int Y, int Z)[Point3.ChebyshevShellCount(distance)];

        var count = Point3.CoordinatesAtChebyshevDistance(s_center, distance, buffer);

        Assert.Equal(buffer.Length, count);
        Assert.Equal(Point3.CoordinatesAtChebyshevDistance(s_center, distance).ToArray(), buffer[..count]);
    }

    [Fact]
    public void CoordinatesInChebyshevDistanceRange_IntoBuffer_MatchesTheEnumerableOverload()
    {
        var buffer = new (int X, int Y, int Z)[Point3.ChebyshevCubeCount(3) - Point3.ChebyshevCubeCount(1)];

        var count = Point3.CoordinatesInChebyshevDistanceRange(s_center, 2, 3, buffer);

        Assert.Equal(buffer.Length, count);
        Assert.Equal(Point3.CoordinatesInChebyshevDistanceRange(s_center, 2, 3).ToArray(), buffer[..count]);
    }

    [Fact]
    public void Coordinates_IntoTooShortBuffer_Throws()
    {
        var buffer = new (int X, int Y, int Z)[3];

        Assert.Throws<ArgumentException>(() => { Point3.CoordinatesAtManhattanDistance(s_center, 2, buffer); });
        Assert.Throws<ArgumentException>(() => { Point3.CoordinatesUpToManhattanDistance(s_center, 2, buffer); });
        Assert.Throws<ArgumentException>(() => { Point3.CoordinatesUpToManhattanDistance(s_center, 2, (0, 0, 0), (5, 5, 5), buffer); });
        Assert.Throws<ArgumentException>(() => { Point3.CoordinatesInManhattanDistanceRange(s_center, 0, 2, buffer); });
        Assert.Throws<ArgumentException>(() => { Point3.CoordinatesUpToChebyshevDistance(s_center, 2, buffer); });
        Assert.Throws<ArgumentException>(() => { Point3.CoordinatesAtChebyshevDistance(s_center, 2, buffer); });
        Assert.Throws<ArgumentException>(() => { Point3.CoordinatesInChebyshevDistanceRange(s_center, 1, 2, buffer); });
    }

    [Fact]
    public void Coordinates_IntoBuffer_OfNegativeDistance_WritesNothing()
    {
        var buffer = new (int X, int Y, int Z)[1];

        Assert.Equal(0, Point3.CoordinatesAtManhattanDistance(s_center, -1, buffer));
        Assert.Equal(0, Point3.CoordinatesUpToManhattanDistance(s_center, -1, buffer));
        Assert.Equal(0, Point3.CoordinatesUpToManhattanDistance(s_center, -1, (0, 0, 0), (5, 5, 5), buffer));
        Assert.Equal(0, Point3.CoordinatesInManhattanDistanceRange(s_center, 3, 2, buffer));
        Assert.Equal(0, Point3.CoordinatesUpToChebyshevDistance(s_center, -1, buffer));
    }

    [Fact]
    public void ManhattanBallCount_FittingTheType_DoesNotOverflow()
    {
        Assert.Equal(973_622_401, Point3.ManhattanBallCount(900));
        Assert.Equal((short)11_521, Point3.ManhattanBallCount((short)20));
        Assert.Equal((sbyte)63, Point3.ManhattanBallCount((sbyte)3));
    }

    [Fact]
    public void Counts_BeyondTheRange_Throw()
    {
        Assert.Throws<OverflowException>(() => Point3.ManhattanSphereCount(40_000));
        Assert.Throws<OverflowException>(() => Point3.ManhattanBallCount(2_000));
        Assert.Throws<OverflowException>(() => Point3.ChebyshevShellCount(10_000));
        Assert.Throws<OverflowException>(() => Point3.ChebyshevCubeCount(1_000));
    }

    [Fact]
    public void Coordinates_IntoBuffer_OfCountBeyondTheirType_AreWritten()
    {
        // none of the counts fits into sbyte
        const sbyte distance = 10;
        (sbyte X, sbyte Y, sbyte Z) center = (1, 2, 3);
        var buffer = new (sbyte X, sbyte Y, sbyte Z)[10_000];

        Assert.Equal(402, Point3.CoordinatesAtManhattanDistance(center, distance, buffer));
        Assert.Equal(1_561, Point3.CoordinatesUpToManhattanDistance(center, distance, buffer));
        Assert.Equal(1_560, Point3.CoordinatesInManhattanDistanceRange(center, (sbyte)1, distance, buffer));
        Assert.Equal(2_402, Point3.CoordinatesAtChebyshevDistance(center, distance, buffer));
        Assert.Equal(9_261, Point3.CoordinatesUpToChebyshevDistance(center, distance, buffer));
        Assert.Equal(9_260, Point3.CoordinatesInChebyshevDistanceRange(center, (sbyte)1, distance, buffer));
        Assert.Throws<ArgumentException>(() => Point3.CoordinatesUpToManhattanDistance(center, distance, new (sbyte X, sbyte Y, sbyte Z)[1_560]));
        Assert.Throws<ArgumentException>(() => Point3.CoordinatesUpToChebyshevDistance((0L, 0L, 0L), long.MaxValue, new (long X, long Y, long Z)[1]));
    }

    [Theory]
    [InlineData(4u, 4u, 4u, 2u, 3u)]
    [InlineData(4u, 5u, 6u, 1u, 4u)]
    public void CoordinatesInChebyshevDistanceRange_OfUnsignedNumbers_LeavesOutTheGap(uint x, uint y, uint z, uint min, uint max)
    {
        (uint X, uint Y, uint Z)[] expected = [.. UnsignedBox(12u).Where(point => IsInChebyshevRange(point, (x, y, z), min, max))];
        var buffer = new (uint X, uint Y, uint Z)[1_000];
        var count = Point3.CoordinatesInChebyshevDistanceRange((x, y, z), min, max, buffer);

        Assert.Equal(expected, Point3.CoordinatesInChebyshevDistanceRange((x, y, z), min, max).Order());
        Assert.Equal(expected, buffer.Take(count).Order());
        Assert.Equal(expected, Point3.CoordinatesInChebyshevDistanceRange((x, y, z), min, max, (0u, 0u, 0u), (12u, 12u, 12u)).Order());
    }

    [Theory]
    [InlineData(1u, 1u, 1u, 0u, 2u)]
    [InlineData(1u, 1u, 1u, 2u, 3u)]
    [InlineData(0u, 3u, 2u, 1u, 4u)]
    [InlineData(3u, 0u, 5u, 4u, 4u)]
    [InlineData(2u, 2u, 2u, 3u, 5u)]
    public void ChebyshevCoordinatesInLimits_OfUnsignedCenterNearZero_AreComplete(uint x, uint y, uint z, uint min, uint max)
    {
        (uint X, uint Y, uint Z) top = (6u, 6u, 6u);

        Assert.Equal(
            UnsignedBox(6u).Where(point => IsInChebyshevRange(point, (x, y, z), min, max)),
            Point3.CoordinatesInChebyshevDistanceRange((x, y, z), min, max, (0u, 0u, 0u), top).Order());
        Assert.Equal(
            UnsignedBox(6u).Where(point => IsInChebyshevRange(point, (x, y, z), 0u, max)),
            Point3.CoordinatesUpToChebyshevDistance((x, y, z), max, (0u, 0u, 0u), top).Order());
        Assert.Equal(
            UnsignedBox(6u).Where(point => IsInChebyshevRange(point, (x, y, z), max, max)),
            Point3.CoordinatesAtChebyshevDistance((x, y, z), max, (0u, 0u, 0u), top).Order());
    }

    private static IEnumerable<(uint X, uint Y, uint Z)> UnsignedBox(uint top)
    {
        for (var x = 0u; x <= top; x++)
        {
            for (var y = 0u; y <= top; y++)
            {
                for (var z = 0u; z <= top; z++)
                    yield return (x, y, z);
            }
        }
    }

    private static bool IsInChebyshevRange((uint X, uint Y, uint Z) point, (uint X, uint Y, uint Z) center, uint min, uint max)
    {
        var distance = Math.Max(
            Math.Max(Math.Abs((long)point.X - center.X), Math.Abs((long)point.Y - center.Y)),
            Math.Abs((long)point.Z - center.Z));
        return distance >= min && distance <= max;
    }
}
