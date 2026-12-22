using BenchmarkDotNet.Attributes;
using SMath.Statistics;

namespace SMath.Benchmarks;

[MemoryDiagnoser]
public class Covariance_Benchmark
{
    private static readonly double[] s_data1 = Enumerable.Range(1, 1000).Select(x => (double)x * 1.5).ToArray();
    private static readonly double[] s_data2 = Enumerable.Range(1, 1000).Select(x => (double)x * 2.3 + 5).ToArray();
    private static readonly List<double> s_dataList1 = s_data1.ToList();
    private static readonly List<double> s_dataList2 = s_data2.ToList();

    [Benchmark]
    public double Eval_ReadOnlySpan()
    {
        return Covariance.Eval(new ReadOnlySpan<double>(s_data1), new ReadOnlySpan<double>(s_data2));
    }

    [Benchmark]
    public double Eval_IEnumerable()
    {
        return Covariance.Eval(s_dataList1, s_dataList2);
    }
}
