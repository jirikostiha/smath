using SMath.Geometry2D;
using Xunit;

namespace SMath.FunctionsN;

public class EuclideanDistanceTests
{
    private static readonly double[] s_point = [3d, 4d];
    private static readonly double[] s_pointA = [1d, 2d];
    private static readonly double[] s_pointB = [4d, 6d];
    private static readonly double[] s_shorter = [1d];

    [Fact]
    public void PlainTextFormula()
    {
        Assert.Equal("sqrt(sum(xi^2))", EuclideanDistance.PlainTextFormula);
    }

    [Fact]
    public void Eval_FromOrigin_Span()
    {
        Assert.Equal(5d, EuclideanDistance.Eval(new ReadOnlySpan<double>(s_point)), 6);
        Assert.Equal(3d, EuclideanDistance.Eval<double>([1d, 2d, 2d]), 6);
        Assert.Equal(0d, EuclideanDistance.Eval<double>([]), 6);
    }

    [Fact]
    public void Eval_FromOrigin_SpanMatchesEnumerable()
    {
        Assert.Equal(
            EuclideanDistance.Eval(s_point.AsEnumerable()),
            EuclideanDistance.Eval(new ReadOnlySpan<double>(s_point)));
    }

    [Fact]
    public void Eval_TwoPoints_Span()
    {
        Assert.Equal(
            5d,
            EuclideanDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_pointB)),
            6);
    }

    [Fact]
    public void Eval_TwoPoints_SpanMatchesEnumerable()
    {
        Assert.Equal(
            EuclideanDistance.Eval(s_pointA.AsEnumerable(), s_pointB.AsEnumerable()),
            EuclideanDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_pointB)));
    }

    [Fact]
    public void Eval_TwoPoints_MatchesPoint2Distance()
    {
        Assert.Equal(
            Point2.Distance((1d, 2d), (4d, 6d)),
            EuclideanDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_pointB)),
            9);
    }

    [Fact]
    public void Eval_InconsistentLengthThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            EuclideanDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_shorter)));
        Assert.Throws<ArgumentException>(() =>
            EuclideanDistance.Eval(s_pointA.AsEnumerable(), s_shorter.AsEnumerable()));
    }
}
