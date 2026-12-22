using BenchmarkDotNet.Attributes;

namespace SMath.Benchmarks;

[MemoryDiagnoser]
public class Summation_Benchmark
{
    private static readonly double[] s_data = Enumerable.Range(1, 10000).Select(x => (double)x).ToArray();
    private static readonly List<double> s_dataList = s_data.ToList();

    [Benchmark]
    public double Eval_ReadOnlySpan()
    {
        return Summation.Eval(new ReadOnlySpan<double>(s_data));
    }

    [Benchmark]
    public double Eval_ReadOnlySpan_WithCount()
    {
        return Summation.Eval(new ReadOnlySpan<double>(s_data), out int _);
    }

    [Benchmark]
    public double Eval_IEnumerable()
    {
        return Summation.Eval((IEnumerable<double>)s_dataList);
    }
}
