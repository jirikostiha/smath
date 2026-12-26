using SMath.Geometry2D;
using Xunit;

namespace SMath.FunctionsN;

public class ChebyshevDistanceTests
{
    private static readonly double[] s_point = [3d, -4d];
    private static readonly double[] s_pointA = [1d, 2d];
    private static readonly double[] s_pointB = [4d, 6d];
    private static readonly double[] s_shorter = [1d];

    [Fact]
    public void PlainTextFormula()
    {
        Assert.Equal("max(|xi|)", ChebyshevDistance.PlainTextFormula);
    }

    [Fact]
    public void Eval_FromOrigin_Span()
    {
        Assert.Equal(4d, ChebyshevDistance.Eval(new ReadOnlySpan<double>(s_point)));
        Assert.Equal(3d, ChebyshevDistance.Eval<double>([1d, -2d, 3d]));
        Assert.Equal(0d, ChebyshevDistance.Eval<double>([]));
    }

    [Fact]
    public void Eval_FromOrigin_Int()
    {
        Assert.Equal(4, ChebyshevDistance.Eval<int>([3, -4]));
    }

    [Fact]
    public void Eval_FromOrigin_SpanMatchesEnumerable()
    {
        Assert.Equal(
            ChebyshevDistance.Eval(s_point.AsEnumerable()),
            ChebyshevDistance.Eval(new ReadOnlySpan<double>(s_point)));
    }

    [Fact]
    public void Eval_TwoPoints_Span()
    {
        Assert.Equal(4d, ChebyshevDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_pointB)));
    }

    [Fact]
    public void Eval_TwoPoints_SpanMatchesEnumerable()
    {
        Assert.Equal(
            ChebyshevDistance.Eval(s_pointA.AsEnumerable(), s_pointB.AsEnumerable()),
            ChebyshevDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_pointB)));
    }

    [Fact]
    public void Eval_TwoPoints_MatchesPoint2ChebyshevDistance()
    {
        Assert.Equal(
            Point2.ChebyshevDistance((1d, 2d), (4d, 6d)),
            ChebyshevDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_pointB)));
    }

    [Fact]
    public void Eval_TwoPoints_Unsigned()
    {
        uint[] lower = [1u, 5u];
        uint[] higher = [3u, 4u];

        Assert.Equal(2u, ChebyshevDistance.Eval<uint>(lower, higher.AsSpan()));
        Assert.Equal(2u, ChebyshevDistance.Eval(lower.AsEnumerable(), higher.AsEnumerable()));
    }

    [Fact]
    public void Eval_InconsistentLengthThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            ChebyshevDistance.Eval(new ReadOnlySpan<double>(s_pointA), new ReadOnlySpan<double>(s_shorter)));
        Assert.Throws<ArgumentException>(() =>
            ChebyshevDistance.Eval(s_pointA.AsEnumerable(), s_shorter.AsEnumerable()));
    }
}
