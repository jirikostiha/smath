using Xunit;
using static System.Math;

namespace SMath.Geometry2D;

public class HyperbolaAngleTests
{
    // hyperbola with a = 4 and b = 3: e = 1.25, the focus inside the right branch at (5, 0)
    private const double MajorRadius = 4d;
    private const double MinorRadius = 3d;
    private const double Eccentricity = 1.25d;

    // the point (a cosh t, b sinh t) seen from the focus, with the x axis turned towards the vertex at (4, 0)
    private static (double X, double Y) FromFocus(double parametricAngle)
        => (5d - MajorRadius * Cosh(parametricAngle), MinorRadius * Sinh(parametricAngle));

    [Theory]
    [InlineData(0d)]
    [InlineData(0.7d)]
    [InlineData(-1.5d)]
    [InlineData(3d)]
    public void PolarAngleIsTheAngleOfThePointSeenFromTheFocus(double parametricAngle)
    {
        var (x, y) = FromFocus(parametricAngle);

        Assert.Equal(Atan2(y, x), Hyperbola.PolarAngle.FromParametricAngle(Eccentricity, parametricAngle), 12);
    }

    [Theory]
    [InlineData(0d)]
    [InlineData(0.7d)]
    [InlineData(-1.5d)]
    [InlineData(3d)]
    public void FocalDistanceIsTheDistanceFromTheFocus(double parametricAngle)
    {
        var (x, y) = FromFocus(parametricAngle);

        Assert.Equal(Sqrt(x * x + y * y), Hyperbola.FocalDistance.FromParametricAngle(MajorRadius, Eccentricity, parametricAngle), 12);
    }

    [Theory]
    [InlineData(0.7d)]
    [InlineData(-1.5d)]
    public void FocalDistanceAgreesWithTheConic(double parametricAngle)
    {
        double polarAngle = Hyperbola.PolarAngle.FromParametricAngle(Eccentricity, parametricAngle);
        double p = Hyperbola.SemiLatusRectum.Length.FromRadius(MajorRadius, MinorRadius);

        Assert.Equal(
            Conic.FocalDistance.FromPolarAngle(p, Eccentricity, polarAngle),
            Hyperbola.FocalDistance.FromParametricAngle(MajorRadius, Eccentricity, parametricAngle),
            12);
    }

    [Theory]
    [InlineData(1.25d, 0d)]
    [InlineData(1.25d, 1.1d)]
    [InlineData(3d, -2d)]
    [InlineData(1.0001d, 0.3d)]
    public void ParametricAngleInvertsThePolarAngle(double eccentricity, double parametricAngle)
        => Assert.Equal(
            parametricAngle,
            Hyperbola.ParametricAngle.FromPolarAngle(eccentricity, Hyperbola.PolarAngle.FromParametricAngle(eccentricity, parametricAngle)),
            10);

    [Fact]
    public void PolarAngleApproachesTheAsymptote()
    {
        double asymptote = Hyperbola.Asymptote.PolarAngle.FromEccentricity(Eccentricity);

        // the asymptote y = b/a * x seen from far away has the direction of the asymptote, its polar angle is pi - atan(b/a)
        Assert.Equal(PI - Atan(MinorRadius / MajorRadius), asymptote, 12);
        Assert.Equal(asymptote, Hyperbola.PolarAngle.FromParametricAngle(Eccentricity, 40d), 12);
        Assert.Equal(-asymptote, Hyperbola.PolarAngle.FromParametricAngle(Eccentricity, -40d), 12);
    }

    [Fact]
    public void ParametricAngleIsNaNBeyondTheAsymptote()
        => Assert.True(double.IsNaN(Hyperbola.ParametricAngle.FromPolarAngle(Eccentricity, 3d)));

    [Theory]
    [InlineData(4d, 3d)]
    [InlineData(1d, 5d)]
    public void AxisRatioIsTheRatioOfTheRadii(double majorRadius, double minorRadius)
        => Assert.Equal(minorRadius / majorRadius, Hyperbola.AxisRatio.FromEccentricity(Hyperbola.Eccentricity.FromRadius(majorRadius, minorRadius)), 12);
}
