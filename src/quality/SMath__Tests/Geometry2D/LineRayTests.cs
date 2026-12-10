using Xunit;

namespace SMath.Geometry2D;

public class LineRayTests
{
    [Fact]
    public void Points()
    {
        Assert.Empty(Line.Ray.Points.Get(0d, 1, 0));

        Assert.Collection(Line.Ray.Points.Get(0d, 1, 1),
            item =>
            {
                Assert.Equal(1, item.X, 6);
                Assert.Equal(0, item.Y, 6);
            });

        Assert.Collection(Line.Ray.Points.Get(double.Pi / 2d, 1, 1),
           item =>
           {
               Assert.Equal(0, item.X, 6);
               Assert.Equal(1, item.Y, 6);
           });
    }

    [Fact]
    public void Points_BufferMatchesEnumerable()
    {
        var buffer = new (double X, double Y)[4];
        var count = Line.Ray.Points.Get(0.7, 1.5, 4, buffer);

        Assert.Equal(4, count);
        Assert.Equal(Line.Ray.Points.Get(0.7, 1.5, 4).ToArray(), buffer[..count]);
    }

    [Fact]
    public void Points_ShortBufferThrows()
    {
        var tooShort = new (double X, double Y)[2];

        Assert.Throws<ArgumentException>(() => Line.Ray.Points.Get(0d, 1d, 3, tooShort));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Points_NonPositiveCountWritesNothing(int count)
    {
        Assert.Equal(0, Line.Ray.Points.Get(0d, 1d, count, Span<(double X, double Y)>.Empty));
    }
}
