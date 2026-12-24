using Xunit;

namespace SMath;

public class PythagorasTheoremTests
{
    [Fact]
    public void Cosine_AlmostEqualSidesOfZeroAngle_IsTheirDifference()
    {
        // the squares of the textbook form cancel to a negative number here
        const double a1 = 5.9656276954177905;
        const double a2 = 5.96562768296524;

        Assert.Equal(a1 - a2, PT.Cosine(a1, a2, 0d), 15);
    }

    [Theory]
    [InlineData(3d, 4d, double.Pi / 2, 5d)]
    [InlineData(2d, 2d, double.Pi / 3, 2d)]
    [InlineData(3d, 4d, double.Pi, 7d)]
    public void Cosine_KnownTriangles(double a1, double a2, double angle, double expected)
        => Assert.Equal(expected, PT.Cosine(a1, a2, angle), 14);
}
