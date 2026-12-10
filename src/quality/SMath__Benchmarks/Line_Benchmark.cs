using BenchmarkDotNet.Attributes;
using SMath.Geometry2D;

namespace SMath.Benchmarks;

public class Line_Benchmark
{
    private const int N = 10000;

    [Benchmark]
    public double Slope_FromAngle()
    {
        double sum = 0;
        for (double i = 0; i < N; i++)
            sum += Line.Slope.FromAngle(i * 0.001);
        return sum;
    }

    [Benchmark]
    public double FromTwoPoints()
    {
        double sum = 0;
        for (double i = 0; i < N; i++)
        {
            var line = Line.FromTwoPoints((i, i + 1), (i + 2, i + 5));
            sum += line.A + line.B + line.C;
        }
        return sum;
    }

    [Benchmark]
    public double Distance_PointToLine()
    {
        double sum = 0;
        var line = (1.0, 2.0, -3.0);
        for (double i = 0; i < N; i++)
            sum += Line.And.Point.Distance.FromGeneralForm(line, (i, i + 1));
        return sum;
    }

    private const int PointCount = 64;

    private readonly (double X, double Y)[] _points = new (double X, double Y)[PointCount];

    [Benchmark]
    public double RayPoints_Enumerable()
    {
        double sum = 0;
        foreach (var pt in Line.Ray.Points.Get(0.7, 1.5, PointCount))
            sum += pt.X + pt.Y;
        return sum;
    }

    [Benchmark]
    public double RayPoints_Span()
    {
        Line.Ray.Points.Get(0.7, 1.5, PointCount, _points);
        double sum = 0;
        foreach (var pt in _points)
            sum += pt.X + pt.Y;
        return sum;
    }

    [Benchmark]
    public double SegmentPoints_Enumerable()
    {
        double sum = 0;
        foreach (var pt in Line.Segment.Points.Get((1.0, 2.0), (30.0, -7.0), PointCount))
            sum += pt.X + pt.Y;
        return sum;
    }

    [Benchmark]
    public double SegmentPoints_Span()
    {
        Line.Segment.Points.Get((1.0, 2.0), (30.0, -7.0), PointCount, _points);
        double sum = 0;
        foreach (var pt in _points)
            sum += pt.X + pt.Y;
        return sum;
    }
}
