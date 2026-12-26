namespace SMath.Statistics;

using System;
using Xunit;

public class KendallCorrelationTest
{
    [Theory]
    [MemberData(nameof(KendallCorrelationData.FullyCorrelatedSequences), MemberType = typeof(KendallCorrelationData))]
    public void EvalArray_FullCorrelation(int[] aSequence, int[] bSequence)
    {
        Assert.Equal(1d, KendallCorrelation.Eval(aSequence, bSequence), 6);
    }

    [Theory]
    [MemberData(nameof(KendallCorrelationData.FullyCorrelatedSequences), MemberType = typeof(KendallCorrelationData))]
    public void EvalSpan_FullCorrelation(int[] aSequence, int[] bSequence)
    {
        Assert.Equal(1d, KendallCorrelation.Eval(new ReadOnlySpan<int>(aSequence), new ReadOnlySpan<int>(bSequence)), 6);
    }

    [Theory]
    [MemberData(nameof(KendallCorrelationData.FullyNegativellyCorrelatedSequences), MemberType = typeof(KendallCorrelationData))]
    public void EvalArray_FullNegativeCorrelation(int[] aSequence, int[] bSequence)
    {
        Assert.Equal(-1, KendallCorrelation.Eval(aSequence, bSequence), 6);
    }

    [Theory]
    [MemberData(nameof(KendallCorrelationData.FullyNegativellyCorrelatedSequences), MemberType = typeof(KendallCorrelationData))]
    public void EvalSpan_FullNegativeCorrelation(int[] aSequence, int[] bSequence)
    {
        Assert.Equal(-1, KendallCorrelation.Eval(new ReadOnlySpan<int>(aSequence), new ReadOnlySpan<int>(bSequence)), 6);
    }

    [Theory]
    [MemberData(nameof(KendallCorrelationData.NotCorrelatedData), MemberType = typeof(KendallCorrelationData))]
    public void EvalArray_NotCorrelated(int[] aSequence, int[] bSequence, double expected)
    {
        Assert.Equal(expected, KendallCorrelation.Eval(aSequence, bSequence), 6);
    }

    [Theory]
    [MemberData(nameof(KendallCorrelationData.NotCorrelatedData), MemberType = typeof(KendallCorrelationData))]
    public void EvalSpan_NotCorrelated(int[] aSequence, int[] bSequence, double expected)
    {
        Assert.Equal(expected, KendallCorrelation.Eval(new ReadOnlySpan<int>(aSequence), new ReadOnlySpan<int>(bSequence)), 6);
    }

    [Theory]
    [MemberData(nameof(KendallCorrelationData.SameValues), MemberType = typeof(KendallCorrelationData))]
    public void EvalArray_SameValues(int[] aSequence, int[] bSequence, double expected)
    {
        Assert.Equal(expected, KendallCorrelation.Eval(aSequence, bSequence), 6);
    }

    [Theory]
    [MemberData(nameof(KendallCorrelationData.SameValues), MemberType = typeof(KendallCorrelationData))]
    public void EvalSpan_SameValues(int[] aSequence, int[] bSequence, double expected)
    {
        Assert.Equal(expected, KendallCorrelation.Eval(new ReadOnlySpan<int>(aSequence), new ReadOnlySpan<int>(bSequence)), 6);
    }

    [Fact]
    public void EvalArray_BothAreEmpty_NoException() =>
        KendallCorrelation.Eval(Array.Empty<double>(), Array.Empty<double>());

    [Fact]
    public void EvalSpan_BothAreEmpty_NoException() =>
        KendallCorrelation.Eval(new ReadOnlySpan<double>(Array.Empty<double>()), new ReadOnlySpan<double>(Array.Empty<double>()));

    [Fact]
    public void EvalArray_DifferentLength_Exception() =>
        Assert.Throws<ArgumentException>(() => KendallCorrelation.Eval(new int[] { 1 }, new int[] { 1, 2 }));

    [Fact]
    public void EvalSpan_DifferentLength_Exception() =>
        Assert.Throws<ArgumentException>(() => KendallCorrelation.Eval(new ReadOnlySpan<int>(new int[] { 1 }), new ReadOnlySpan<int>(new int[] { 1, 2 })));

    [Fact]
    public void Eval_TiesNanAndSignedZero_SameAsPairByPair()
    {
        double[] values = [double.NaN, double.NegativeInfinity, -1, -0d, 0d, 1, 2, double.PositiveInfinity];
        var random = new Random(1);
        for (int length = 0; length < 60; length++)
        {
            var a = Enumerable.Range(0, length).Select(_ => values[random.Next(values.Length)]).ToArray();
            var b = Enumerable.Range(0, length).Select(_ => values[random.Next(values.Length)]).ToArray();

            Assert.Equal(EvalPairByPair(a, b), KendallCorrelation.Eval(a, b));
        }
    }

    // definition of tau-b
    private static double EvalPairByPair(double[] a, double[] b)
    {
        long score = 0;
        long untiedA = 0;
        long untiedB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            for (int j = i + 1; j < a.Length; j++)
            {
                var signA = Math.Sign(a[i].CompareTo(a[j]));
                var signB = Math.Sign(b[i].CompareTo(b[j]));
                score += signA * signB;
                untiedA += Math.Abs(signA);
                untiedB += Math.Abs(signB);
            }
        }

        return untiedA != 0 && untiedB != 0 ? score / Math.Sqrt((double)untiedA * untiedB) : double.NaN;
    }
}
