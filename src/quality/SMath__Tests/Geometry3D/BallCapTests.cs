namespace SMath.Geometry3D;

using System;
using Xunit;

public class BallCapTests
{
    [Fact]
    public void SurfaceAreaOfZeroCapHeight() => Assert.Equal(0d, BallCap.Surface.Area.FromCapHeight(1d, 0d), 5);

    [Fact]
    public void SurfaceAreaOfZeroPolarAngle() => Assert.Equal(0d, BallCap.Surface.Area.FromPolarAngle(1d, 0d), 5);

    [Fact]
    public void SurfaceAreaOfZeroCapRadius() => Assert.Equal(0d, BallCap.Surface.Area.FromCapRadius(0d, 0d), 4);

    [Fact]
    public void SurfaceAreaOfHemisphere() => Assert.Equal(9.424778, BallCap.Surface.Area.FromCapHeight(1d, 1d), 4);

    [Fact]
    public void SurfaceAreaOfHemisphereByCapRadius() => Assert.Equal(9.424778, BallCap.Surface.Area.FromCapRadius(1d, 1d), 4);

    [Fact]
    public void SurfaceAreaOfHemisphereByPolarAngle() => Assert.Equal(9.424778, BallCap.Surface.Area.FromPolarAngle(1d, Math.PI / 2d), 4);

    [Fact]
    public void VolumeOfZeroCapHeight() => Assert.Equal(0d, BallCap.Region.Volume.FromCapHeight(1d, 0d), 5);

    [Fact]
    public void VolumeOfZeroPolarAngle() => Assert.Equal(0d, BallCap.Region.Volume.FromPolarAngle(1d, 0d), 5);

    [Fact]
    public void VolumeOfZeroCapRadius() => Assert.Equal(0d, BallCap.Region.Volume.FromCapRadius(0d, 0d), 4);

    [Fact]
    public void VolumeOfHemisphere() => Assert.Equal(2.094395, BallCap.Region.Volume.FromCapHeight(1d, 1d), 4);

    [Fact]
    public void VolumeOfHemisphereByCapRadius() => Assert.Equal(2.094395, BallCap.Region.Volume.FromCapRadius(1d, 1d), 4);

    [Fact]
    public void VolumeOfHemisphereByPolarAngle() => Assert.Equal(2.094395, BallCap.Region.Volume.FromPolarAngle(1d, Math.PI / 2d), 4);

    [Fact]
    public void VolumeOfFlatCapByPolarAngle_KeepsThePrecision()
    {
        const float angle = 1e-3f;
        // pi * h^2 * (3 - h) / 3 of the height h = angle^2 / 2
        var height = (double)angle * angle / 2d;

        Assert.Equal(1d, BallCap.Region.Volume.FromPolarAngle(1f, angle) / (Math.PI * height * height * (3d - height) / 3d), 1e-5);
    }

    [Fact]
    public void VolumeOfWholeBallByPolarAngle() => Assert.Equal(4d * Math.PI * 8d / 3d, BallCap.Region.Volume.FromPolarAngle(2d, Math.PI), 12);
}
