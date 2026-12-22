using SMath.Geometry2D;
using Xunit;

namespace SMath.FunctionsN;

public class ManhattanDistanceTests
{
    private static readonly double[] s_point = [3d, -4d];
    private static readonly double[] s_pointA = [1d, 2d];
    private static readonly double[] s_pointB = [4d, 6d];
    private static readonly double[] s_shorter = [1d];

    [Fact]
    public void PlainTextFormula()
    {
        Assert.Equal("sum(|xi|)", ManhattanDistance.PlainTextFormula);
    }

    [Fact]
    public void Eval_FromOrigin_Span()
    {
        Assert.Equal(7d, ManhattanDistance.Eval(new ReadOnlySpan<double>(s_point)));
        Assert.Equal(6d, ManhattanDistance.Eval<double>([1d, -2d, 3d]));
        Assert.Equal(0d, ManhattanDistance.Eval<double>([]));
    }

    [Fact]
    public void Eval_FromOrigin_Int()
    {
        Assert.Equal(7, ManhattanDistance.Eval<int>([3, -4]));
    }

    [Fact]
    public void Eval_FromOrigin_SpanMatchesEnumerable()
    {
        Assert.Equal(
            ManhattanDistance.Eval(s_point.AsEnumerable()),
            ManhattanDistance.Eval(new ReadOnlySpan<double>(s_point)));
    }

    [Fact]
    public void Eval_TwoPoints_Span()
    {
        Assert.Equal(7d, ManhattanDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_pointB)));
    }

    [Fact]
    public void Eval_TwoPoints_SpanMatchesEnumerable()
    {
        Assert.Equal(
            ManhattanDistance.Eval(s_pointA.AsEnumerable(), s_pointB.AsEnumerable()),
            ManhattanDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_pointB)));
    }

    [Fact]
    public void Eval_TwoPoints_MatchesPoint2ManhattanDistance()
    {
        Assert.Equal(
            Point2.ManhattanDistance((1d, 2d), (4d, 6d)),
            ManhattanDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_pointB)));
    }

    [Fact]
    public void Eval_InconsistentLengthThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            ManhattanDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_shorter)));
        Assert.Throws<ArgumentException>(() =>
            ManhattanDistance.Eval(s_pointA.AsEnumerable(), s_shorter.AsEnumerable()));
    }
}
