using BenchmarkDotNet.Attributes;
using SMath.Statistics;

namespace SMath.Benchmarks;

[MemoryDiagnoser]
public class Variance_Benchmark
{
    private static readonly double[] s_data = Enumerable.Range(1, 1000).Select(x => (double)x * 1.5).ToArray();
    private static readonly List<double> s_dataList = s_data.ToList();

    [Benchmark]
    public double Sample_ReadOnlySpan()
    {
        return Variance.Sample.Eval(new ReadOnlySpan<double>(s_data));
    }

    [Benchmark]
    public double Sample_IEnumerable()
    {
        return Variance.Sample.Eval((IEnumerable<double>)s_dataList);
    }

    [Benchmark]
    public double Population_ReadOnlySpan()
    {
        return Variance.Population.Eval(new ReadOnlySpan<double>(s_data));
    }

    [Benchmark]
    public double Population_IEnumerable()
    {
        return Variance.Population.Eval((IEnumerable<double>)s_dataList);
    }
}
