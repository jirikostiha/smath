using Xunit;

namespace SMath.Geometry3D;

public class RotationQuaternionTests
{
    private const int Precision = 12;

    private static readonly (double X, double Y, double Z) s_axis = GeometricVector3.Cartesian.Normalized((1d, 2d, -0.5d));
    private static readonly (double X, double Y, double Z) s_vector = (1d, -2d, 3d);

    private static void AssertClose((double X, double Y, double Z) expected, (double X, double Y, double Z) actual)
    {
        Assert.Equal(expected.X, actual.X, Precision);
        Assert.Equal(expected.Y, actual.Y, Precision);
        Assert.Equal(expected.Z, actual.Z, Precision);
    }

    [Fact]
    public void FromAxisAngleRotatesLikeTheRodriguesRotation()
    {
        var rotated = RotationQuaternion.Rotate(RotationQuaternion.FromAxisAngle(s_axis, 0.7d), s_vector);

        AssertClose(GeometricVector3.Rotation.FromCartesian(s_vector, s_axis, 0.7d), rotated);
    }

    [Fact]
    public void MultiplyAppliesTheSecondRotationFirst()
    {
        var first = RotationQuaternion.FromAxisAngle((0d, 0d, 1d), 0.4d);
        var second = RotationQuaternion.FromAxisAngle((1d, 0d, 0d), -1.1d);

        var composed = RotationQuaternion.Rotate(RotationQuaternion.Multiply(first, second), s_vector);

        AssertClose(RotationQuaternion.Rotate(first, RotationQuaternion.Rotate(second, s_vector)), composed);
    }

    [Fact]
    public void MultiplyWithTheConjugateIsTheIdentity()
    {
        var quaternion = RotationQuaternion.FromAxisAngle(s_axis, 2.3d);

        var product = RotationQuaternion.Multiply(quaternion, RotationQuaternion.Conjugate(quaternion));

        Assert.Equal(0d, product.X, Precision);
        Assert.Equal(0d, product.Y, Precision);
        Assert.Equal(0d, product.Z, Precision);
        Assert.Equal(1d, product.W, Precision);
    }

    [Fact]
    public void SlerpAtTheEndsGivesTheEnds()
    {
        var from = RotationQuaternion.FromAxisAngle(s_axis, 0.3d);
        var to = RotationQuaternion.FromAxisAngle(s_axis, 1.9d);

        AssertClose(RotationQuaternion.Rotate(from, s_vector), RotationQuaternion.Rotate(RotationQuaternion.Slerp(from, to, 0d), s_vector));
        AssertClose(RotationQuaternion.Rotate(to, s_vector), RotationQuaternion.Rotate(RotationQuaternion.Slerp(from, to, 1d), s_vector));
    }

    [Fact]
    public void SlerpOfTwoRotationsAboutOneAxisHalvesTheAngle()
    {
        var identity = (0d, 0d, 0d, 1d);
        var to = RotationQuaternion.FromAxisAngle(s_axis, 1.2d);

        var halfway = RotationQuaternion.Slerp(identity, to, 0.5d);

        AssertClose(GeometricVector3.Rotation.FromCartesian(s_vector, s_axis, 0.6d), RotationQuaternion.Rotate(halfway, s_vector));
    }

    [Fact]
    public void SlerpToTheNegativeOfAQuaternionTakesTheSameWay()
    {
        var from = RotationQuaternion.FromAxisAngle(s_axis, 0.2d);
        var to = RotationQuaternion.FromAxisAngle(s_axis, 1.4d);
        var negated = (-to.X, -to.Y, -to.Z, -to.W);

        AssertClose(
            RotationQuaternion.Rotate(RotationQuaternion.Slerp(from, to, 0.3d), s_vector),
            RotationQuaternion.Rotate(RotationQuaternion.Slerp(from, negated, 0.3d), s_vector));
    }

    [Fact]
    public void SlerpOfEqualQuaternionsIsTheQuaternion()
    {
        var quaternion = RotationQuaternion.FromAxisAngle(s_axis, 0.9d);

        var result = RotationQuaternion.Slerp(quaternion, quaternion, 0.4d);

        Assert.Equal(quaternion.X, result.X, Precision);
        Assert.Equal(quaternion.W, result.W, Precision);
    }
}
