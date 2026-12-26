using Xunit;

namespace SMath.Geometry4D;

public class GeometricVector4Tests
{
    [Fact]
    public void MagnitudeFromCartesian() => Assert.Equal(5d, GeometricVector4.Magnitude.FromCartesian((1d, 2d, 2d, 4d)), 12);

    [Fact]
    public void MagnitudeSquaredIsTheSquareOfTheMagnitude() => Assert.Equal(25d, GeometricVector4.MagnitudeSquared.FromCartesian((1d, 2d, 2d, 4d)));

    [Fact]
    public void CartesianFromCartesianVectorsSumsTheVectors() =>
        Assert.Equal((4d, 0d, 2d, 6d), GeometricVector4.Cartesian.FromCartesianVectors((1d, 2d, 3d, 4d), (3d, -2d, -1d, 2d)));

    [Fact]
    public void NormalizedHasTheUnitLength()
    {
        var vector = GeometricVector4.Cartesian.Normalized((1d, -2d, 0.5d, 3d));

        Assert.Equal(1d, GeometricVector4.Magnitude.FromCartesian(vector), 12);
    }

    [Fact]
    public void NormalizedOfZeroIsZero() => Assert.Equal((0d, 0d, 0d, 0d), GeometricVector4.Cartesian.Normalized((0d, 0d, 0d, 0d)));

    [Fact]
    public void DotProductOfPerpendicularVectorsIsZero() => Assert.Equal(0d, GeometricVector4.DotProduct.FromCartesian((1d, 2d, 0d, 0d), (-2d, 1d, 5d, 7d)));

    [Fact]
    public void DotProductFromCartesian() => Assert.Equal(20d, GeometricVector4.DotProduct.FromCartesian((1d, 2d, 3d, 4d), (4d, 3d, 2d, 1d)));

    [Fact]
    public void AngleOfPerpendicularVectorsIsAQuarterTurn() =>
        Assert.Equal(Math.PI / 2d, GeometricVector4.Angle.FromCartesian((0d, 0d, 3d, 0d), (0d, 0d, 0d, 2d)), 12);

    [Fact]
    public void AngleOfOppositeVectorsIsAHalfTurn() => Assert.Equal(Math.PI, GeometricVector4.Angle.FromCartesian((1d, 2d, 3d, 4d), (-1d, -2d, -3d, -4d)), 12);

    [Fact]
    public void AngleOfNearlyParallelVectorsStaysAccurate() =>
        Assert.Equal(1e-9d, GeometricVector4.Angle.FromCartesian((1d, 0d, 0d, 0d), (1d, 1e-9d, 0d, 0d)), 15);

    [Fact]
    public void AngleWithAZeroVectorIsZero() => Assert.Equal(0d, GeometricVector4.Angle.FromCartesian((0d, 0d, 0d, 0d), (1d, 2d, 3d, 4d)));

    [Fact]
    public void DistanceFromCartesian() => Assert.Equal(5d, GeometricVector4.Distance.FromCartesian((1d, 1d, 1d, 1d), (2d, 3d, 3d, 5d)), 12);

    [Fact]
    public void DirectionFromCartesian() => Assert.Equal((1d, 2d, 2d, 4d), GeometricVector4.Direction.FromCartesian((1d, 1d, 1d, 1d), (2d, 3d, 3d, 5d)));

    [Fact]
    public void ProjectionIsThePartParallelToTheDirection() =>
        Assert.Equal((0d, 0d, 0d, 4d), GeometricVector4.Projection.FromCartesian((1d, 2d, 3d, 4d), (0d, 0d, 0d, 2d)));

    [Fact]
    public void RejectionIsThePartPerpendicularToTheDirection() =>
        Assert.Equal((1d, 2d, 3d, 0d), GeometricVector4.Rejection.FromCartesian((1d, 2d, 3d, 4d), (0d, 0d, 0d, 2d)));

    [Fact]
    public void ProjectionAndRejectionOfAZeroDirection()
    {
        Assert.Equal((0d, 0d, 0d, 0d), GeometricVector4.Projection.FromCartesian((1d, 2d, 3d, 4d), (0d, 0d, 0d, 0d)));
        Assert.Equal((1d, 2d, 3d, 4d), GeometricVector4.Rejection.FromCartesian((1d, 2d, 3d, 4d), (0d, 0d, 0d, 0d)));
    }

    [Fact]
    public void MagnitudeFromCartesianVectorsIsTheMagnitudeOfTheSum() =>
        Assert.Equal(5d, GeometricVector4.Magnitude.FromCartesianVectors((1d, 1d, 1d, 1d), (0d, 1d, 1d, 3d)), 12);

    [Fact]
    public void HypersphericalOfTheWAxis()
    {
        var (magnitude, φ1, φ2, φ3) = GeometricVector4.Hyperspherical.FromCartesian((0d, 0d, 0d, 2d));

        Assert.Equal(2d, magnitude, 12);
        Assert.Equal(Math.PI / 2d, φ1, 12);
        Assert.Equal(Math.PI / 2d, φ2, 12);
        Assert.Equal(Math.PI / 2d, φ3, 12);
    }

    [Fact]
    public void HypersphericalRoundTrip()
    {
        var (magnitude, φ1, φ2, φ3) = GeometricVector4.Hyperspherical.FromCartesian((1d, -2d, 0.5d, -3d));
        var (x, y, z, w) = GeometricVector4.Cartesian.FromHyperspherical(magnitude, φ1, φ2, φ3);

        Assert.Equal(1d, x, 12);
        Assert.Equal(-2d, y, 12);
        Assert.Equal(0.5d, z, 12);
        Assert.Equal(-3d, w, 12);
    }

    [Fact]
    public void CrossProductOfTheFirstThreeAxesIsTheFourth() =>
        Assert.Equal((0d, 0d, 0d, 1d), GeometricVector4.CrossProduct.FromCartesian((1d, 0d, 0d, 0d), (0d, 1d, 0d, 0d), (0d, 0d, 1d, 0d)));

    [Fact]
    public void CrossProductOfTheLastThreeAxesIsTheNegativeFirst() =>
        Assert.Equal((-1d, 0d, 0d, 0d), GeometricVector4.CrossProduct.FromCartesian((0d, 1d, 0d, 0d), (0d, 0d, 1d, 0d), (0d, 0d, 0d, 1d)));

    [Fact]
    public void CrossProductIsPerpendicularToItsVectors()
    {
        (double X, double Y, double Z, double W) a = (1d, 2d, 3d, 4d), b = (-2d, 0d, 5d, 1d), c = (3d, -1d, 2d, 7d);

        var cross = GeometricVector4.CrossProduct.FromCartesian(a, b, c);

        Assert.Equal(0d, GeometricVector4.DotProduct.FromCartesian(cross, a));
        Assert.Equal(0d, GeometricVector4.DotProduct.FromCartesian(cross, b));
        Assert.Equal(0d, GeometricVector4.DotProduct.FromCartesian(cross, c));
    }

    [Fact]
    public void HypervolumeOfScaledAxesIsTheProductOfTheScales() =>
        Assert.Equal(120d, GeometricVector4.Hypervolume.FromCartesian((2d, 0d, 0d, 0d), (0d, 3d, 0d, 0d), (0d, 0d, 4d, 0d), (0d, 0d, 0d, 5d)));

    [Fact]
    public void HypervolumeChangesSignWhenTwoVectorsSwap() =>
        Assert.Equal(-120d, GeometricVector4.Hypervolume.FromCartesian((0d, 3d, 0d, 0d), (2d, 0d, 0d, 0d), (0d, 0d, 4d, 0d), (0d, 0d, 0d, 5d)));

    [Fact]
    public void HypervolumeOfDependentVectorsIsZero() =>
        Assert.Equal(0d, GeometricVector4.Hypervolume.FromCartesian((1d, 2d, 3d, 4d), (2d, 4d, 6d, 8d), (0d, 1d, 0d, 0d), (0d, 0d, 0d, 1d)));

    [Theory]
    [InlineData(4d, -2d, 0.5d, 3d)]
    [InlineData(1d, -5d, 0.5d, 3d)]
    [InlineData(1d, -2d, 6d, 3d)]
    [InlineData(1d, -2d, 0.5d, 3d)]
    public void OrthonormalBasisFromOneVector(double x, double y, double z, double w)
    {
        var basis = GeometricVector4.OrthonormalBasis.FromCartesian((x, y, z, w));

        AssertRightHandedOrthonormal(basis);
        var e1 = GeometricVector4.Cartesian.Normalized((x, y, z, w));
        Assert.Equal(1d, GeometricVector4.DotProduct.FromCartesian(basis.E1, e1), 12);
    }

    [Fact]
    public void OrthonormalBasisOfAZeroVectorIsZero()
    {
        var zero = (0d, 0d, 0d, 0d);

        Assert.Equal((zero, zero, zero, zero), GeometricVector4.OrthonormalBasis.FromCartesian(zero));
    }

    [Fact]
    public void OrthonormalBasisFromThreeVectors()
    {
        var basis = GeometricVector4.OrthonormalBasis.FromCartesian((2d, 0d, 0d, 0d), (1d, 3d, 0d, 0d), (1d, 1d, 4d, 0d));

        AssertRightHandedOrthonormal(basis);
        Assert.Equal(((1d, 0d, 0d, 0d), (0d, 1d, 0d, 0d), (0d, 0d, 1d, 0d), (0d, 0d, 0d, 1d)), basis);
    }

    [Fact]
    public void OrthonormalBasisOfDependentVectorsHasZeroVectors()
    {
        var basis = GeometricVector4.OrthonormalBasis.FromCartesian((2d, 0d, 0d, 0d), (5d, 0d, 0d, 0d), (0d, 1d, 0d, 0d));

        Assert.Equal((0d, 0d, 0d, 0d), basis.E2);
        Assert.Equal((0d, 0d, 0d, 0d), basis.E4);
    }

    [Fact]
    public void RotationInAPlaneKeepsThePerpendicularPart()
    {
        var (x, y, z, w) = GeometricVector4.Rotation.FromCartesian((1d, 0d, 0d, 5d), (1d, 0d, 0d, 0d), (0d, 1d, 0d, 0d), Math.PI / 2d);

        Assert.Equal(0d, x, 12);
        Assert.Equal(1d, y, 12);
        Assert.Equal(0d, z, 12);
        Assert.Equal(5d, w, 12);
    }

    [Fact]
    public void RotationKeepsTheMagnitude()
    {
        var basis = GeometricVector4.OrthonormalBasis.FromCartesian((1d, 1d, 1d, 1d), (0d, 1d, -1d, 2d), (0d, 0d, 1d, 0d));

        var rotated = GeometricVector4.Rotation.FromCartesian((1d, -2d, 0.5d, 3d), basis.E1, basis.E2, 0.7d);

        Assert.Equal(GeometricVector4.Magnitude.FromCartesian((1d, -2d, 0.5d, 3d)), GeometricVector4.Magnitude.FromCartesian(rotated), 12);
    }

    [Fact]
    public void RotationAroundACenter()
    {
        var (x, y, z, w) = GeometricVector4.Rotation.FromCartesian((2d, 1d, 0d, 0d), (1d, 1d, 0d, 0d), (1d, 0d, 0d, 0d), (0d, 1d, 0d, 0d), Math.PI / 2d);

        Assert.Equal(1d, x, 12);
        Assert.Equal(2d, y, 12);
        Assert.Equal(0d, z, 12);
        Assert.Equal(0d, w, 12);
    }

    private static void AssertRightHandedOrthonormal(((double X, double Y, double Z, double W) E1, (double X, double Y, double Z, double W) E2, (double X, double Y, double Z, double W) E3, (double X, double Y, double Z, double W) E4) basis)
    {
        var vectors = new[] { basis.E1, basis.E2, basis.E3, basis.E4 };
        for (int i = 0; i < vectors.Length; i++)
        {
            for (int j = 0; j < vectors.Length; j++)
            {
                Assert.Equal(i == j ? 1d : 0d, GeometricVector4.DotProduct.FromCartesian(vectors[i], vectors[j]), 12);
            }
        }

        Assert.Equal(1d, GeometricVector4.Hypervolume.FromCartesian(basis.E1, basis.E2, basis.E3, basis.E4), 12);
    }

    [Fact]
    public void ReflectionFlipsTheComponentAlongTheNormal() =>
        Assert.Equal((1d, 2d, 3d, -4d), GeometricVector4.Reflection.FromCartesian((1d, 2d, 3d, 4d), (0d, 0d, 0d, 1d)));

    [Fact]
    public void OrthonormalBasis_OfVectorsDependentWithinTheRounding_HasNoThirdVector()
    {
        var vector1 = (0.1, 0.7, -0.3, 0.2);
        var vector2 = (0.3, -0.1, 0.9, 0.4);
        var dependent = (0.1 * 1.1 + 0.3 * 0.7, 0.7 * 1.1 - 0.1 * 0.7, -0.3 * 1.1 + 0.9 * 0.7, 0.2 * 1.1 + 0.4 * 0.7);

        var (_, e2, e3, e4) = GeometricVector4.OrthonormalBasis.FromCartesian(vector1, vector2, dependent);

        Assert.Equal(1d, GeometricVector4.Magnitude.FromCartesian(e2), 1e-14);
        Assert.Equal((0d, 0d, 0d, 0d), e3);
        Assert.Equal((0d, 0d, 0d, 0d), e4);
    }

    [Fact]
    public void FromCartesianVectors_OfNull_Throws()
    {
        (double X, double Y, double Z, double W)[] vectors = null!;

        Assert.Throws<ArgumentNullException>(() => GeometricVector4.Cartesian.FromCartesianVectors(vectors));
        Assert.Throws<ArgumentNullException>(() => GeometricVector4.Magnitude.FromCartesianVectors(vectors));
    }
}
