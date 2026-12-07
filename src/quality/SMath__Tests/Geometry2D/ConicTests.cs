using Xunit;
using static System.Math;

namespace SMath.Geometry2D;

public class ConicTests
{
    // ellipse with a = 5 and b = 4: e = 0.6, p = b^2 / a = 3.2, foci at x = +-3
    private const double MajorRadius = 5d;
    private const double MinorRadius = 4d;
    private const double Eccentricity = 0.6d;
    private const double SemiLatusRectum = 3.2d;

    [Theory]
    [InlineData(0d, 2d)]
    [InlineData(PI, 8d)]
    [InlineData(PI / 2d, SemiLatusRectum)]
    public void FocalDistanceReachesTheVerticesAndTheSemiLatusRectum(double polarAngle, double expected)
        => Assert.Equal(expected, Conic.FocalDistance.FromPolarAngle(SemiLatusRectum, Eccentricity, polarAngle), 12);

    [Theory]
    [InlineData(0d)]
    [InlineData(1.2d)]
    [InlineData(-2.5d)]
    [InlineData(3d)]
    public void FocalDistanceOfAnEllipseAgreesFromThePolarAndTheParametricAngle(double parametricAngle)
    {
        // the point (a cos t, b sin t) seen from the focus (c, 0)
        double x = MajorRadius * Cos(parametricAngle) - 3d;
        double y = MinorRadius * Sin(parametricAngle);

        Assert.Equal(Sqrt(x * x + y * y), Ellipse.FocalDistance.FromParametricAngle(MajorRadius, Eccentricity, parametricAngle), 12);
        Assert.Equal(Sqrt(x * x + y * y), Conic.FocalDistance.FromPolarAngle(SemiLatusRectum, Eccentricity, Atan2(y, x)), 12);
    }

    [Theory]
    [InlineData(0d)]
    [InlineData(1.2d)]
    [InlineData(-2.5d)]
    [InlineData(3d)]
    public void PolarAngleOfAnEllipseIsTheAngleOfThePointSeenFromTheFocus(double parametricAngle)
    {
        double x = MajorRadius * Cos(parametricAngle) - 3d;
        double y = MinorRadius * Sin(parametricAngle);

        Assert.Equal(Atan2(y, x), Ellipse.PolarAngle.FromParametricAngle(Eccentricity, parametricAngle), 12);
    }

    [Theory]
    [InlineData(1d)]
    [InlineData(3.5d)]
    [InlineData(-3.5d)]
    [InlineData(1d + 2d * PI)]
    [InlineData(7d - 20d * PI)]
    public void PolarAngleStaysInTheTurnOfTheParametricAngle(double parametricAngle)
    {
        double polarAngle = Ellipse.PolarAngle.FromParametricAngle(Eccentricity, parametricAngle);

        // the same point, and the two angles less than pi apart
        Assert.Equal(Cos(Atan2(MinorRadius * Sin(parametricAngle), MajorRadius * Cos(parametricAngle) - 3d)), Cos(polarAngle), 10);
        Assert.InRange(polarAngle - parametricAngle, -PI, PI);
    }

    [Theory]
    [InlineData(0.6d, 1d)]
    [InlineData(0.6d, 3.5d)]
    [InlineData(0.9d, -2d)]
    [InlineData(0d, 2d)]
    [InlineData(0.6d, 1d + 4d * PI)]
    public void ParametricAngleInvertsThePolarAngle(double eccentricity, double parametricAngle)
        => Assert.Equal(
            parametricAngle,
            Ellipse.ParametricAngle.FromPolarAngle(eccentricity, Ellipse.PolarAngle.FromParametricAngle(eccentricity, parametricAngle)),
            12);

    [Theory]
    [InlineData(0d)]
    [InlineData(PI)]
    [InlineData(-PI)]
    public void PolarAngleEqualsTheParametricAngleAtTheVertices(double angle)
        => Assert.Equal(angle, Ellipse.PolarAngle.FromParametricAngle(Eccentricity, angle), 12);

    [Fact]
    public void FocalDistanceOfAHyperbolaMatchesItsCanonicalForm()
    {
        // hyperbola with a = 4 and b = 3: e = 1.25, p = 2.25, the focus (5, 0) and the point above it at the semi-latus rectum
        double p = Hyperbola.SemiLatusRectum.Length.FromRadius(4d, 3d);

        Assert.Equal(1d, Conic.FocalDistance.FromPolarAngle(p, 1.25d, 0d), 12);
        Assert.Equal(Hyperbola.Point.YFromX(4d, 3d, 5d), Conic.FocalDistance.FromPolarAngle(p, 1.25d, PI / 2d), 12);
    }

    [Theory]
    [InlineData(0.5d)]
    [InlineData(1.5d)]
    [InlineData(-2d)]
    public void TangentElevationIsTheAngleOfTheTangentToThePerpendicularOfTheRadius(double polarAngle)
    {
        // numeric derivative of the point (r cos theta, r sin theta) along the polar angle
        const double h = 1e-6;
        (double X, double Y) Point(double angle)
        {
            double r = Conic.FocalDistance.FromPolarAngle(SemiLatusRectum, Eccentricity, angle);
            return (r * Cos(angle), r * Sin(angle));
        }

        var (x1, y1) = Point(polarAngle - h);
        var (x2, y2) = Point(polarAngle + h);
        var (tx, ty) = (x2 - x1, y2 - y1);

        // the components of the tangent along the radius and along its perpendicular
        double radial = tx * Cos(polarAngle) + ty * Sin(polarAngle);
        double transverse = -tx * Sin(polarAngle) + ty * Cos(polarAngle);

        Assert.Equal(Atan2(radial, transverse), Conic.TangentLine.Elevation.FromPolarAngle(Eccentricity, polarAngle), 8);
    }

    [Theory]
    [InlineData(Eccentricity, 0d)]
    [InlineData(Eccentricity, PI)]
    [InlineData(0d, 1.3d)]
    [InlineData(2d, 0d)]
    public void TangentElevationIsZeroAtTheVerticesAndOnACircle(double eccentricity, double polarAngle)
        => Assert.Equal(0d, Conic.TangentLine.Elevation.FromPolarAngle(eccentricity, polarAngle), 12);

    [Fact]
    public void TangentElevationOfAParabolaIsHalfThePolarAngle()
        => Assert.Equal(0.6d, Conic.TangentLine.Elevation.FromPolarAngle(1d, 1.2d), 12);

    [Theory]
    [InlineData(5d, 4d)]
    [InlineData(4d, 4d)]
    [InlineData(10d, 0.5d)]
    public void SemiLatusRectumOfAnEllipseMatchesItsRadii(double majorRadius, double minorRadius)
        => Assert.Equal(
            Ellipse.SemiLatusRectum.Length.FromRadius(majorRadius, minorRadius),
            Conic.SemiLatusRectum.Length.FromSemiMajorAxis(majorRadius, Ellipse.Eccentricity.FromRadius(majorRadius, minorRadius)),
            12);

    [Theory]
    [InlineData(4d, 3d)]
    [InlineData(1d, 5d)]
    public void SemiLatusRectumOfAHyperbolaMatchesItsRadiiWithANegativeSemiMajorAxis(double majorRadius, double minorRadius)
        => Assert.Equal(
            Hyperbola.SemiLatusRectum.Length.FromRadius(majorRadius, minorRadius),
            Conic.SemiLatusRectum.Length.FromSemiMajorAxis(-majorRadius, Hyperbola.Eccentricity.FromRadius(majorRadius, minorRadius)),
            12);

    [Fact]
    public void SemiLatusRectumKeepsItsPrecisionCloseToAParabola()
    {
        // 1 - e is exact close to 1 (Sterbenz lemma), so (1 - e) * (1 + e) keeps the full relative precision
        const double eccentricity = 1d - 1e-12;
        const double gap = 1d - eccentricity;

        Assert.Equal(1d, Conic.SemiLatusRectum.Length.FromSemiMajorAxis(1d, eccentricity) / (gap * (2d - gap)), 14);
    }
}
