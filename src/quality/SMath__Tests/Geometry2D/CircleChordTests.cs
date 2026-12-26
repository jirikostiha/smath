using Xunit;
using static System.Math;

namespace SMath.Geometry2D;

public class CircleChordTests
{
    [Fact]
    public void Length()
    {
        Assert.Equal(2d * Sin(0.5d), Circle.Chord.Length.FromAngle(1d, 1d));
    }

    [Fact]
    public void Sagitta()
    {
        // 1 - cos(0.5) by the series, the subtraction in double loses its last digits
        Assert.Equal(0.12241743810962728, Circle.Chord.Sagitta.FromAngle(1d, 1d), 3e-17);
    }

    [Fact]
    public void Apothem()
    {
        Assert.Equal(Cos(0.5d), Circle.Chord.Apothem.FromAngle(1d, 1d));
    }
}
