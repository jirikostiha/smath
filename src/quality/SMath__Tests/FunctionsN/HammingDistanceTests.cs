using Xunit;

namespace SMath.FunctionsN;

public class HammingDistanceTests
{
    private static readonly string[] s_sequenceA = ["a", "b", "c", "d"];
    private static readonly string[] s_sequenceB = ["a", "x", "c", "y"];
    private static readonly string[] s_shorter = ["a", "b"];

    [Fact]
    public void PlainTextFormula()
    {
        Assert.Equal("count(xi != yi)", HammingDistance.PlainTextFormula);
    }

    [Fact]
    public void Eval_Span()
    {
        Assert.Equal(
            2,
            HammingDistance.Eval(new ReadOnlySpan<string>(s_sequenceA), new ReadOnlySpan<string>(s_sequenceB)));
        Assert.Equal(
            0,
            HammingDistance.Eval(new ReadOnlySpan<string>(s_sequenceA), new ReadOnlySpan<string>(s_sequenceA)));
        Assert.Equal(0, HammingDistance.Eval<string>([], []));
    }

    [Fact]
    public void Eval_SpanMatchesEnumerable()
    {
        Assert.Equal(
            HammingDistance.Eval(s_sequenceA.AsEnumerable(), s_sequenceB.AsEnumerable()),
            HammingDistance.Eval(new ReadOnlySpan<string>(s_sequenceA), new ReadOnlySpan<string>(s_sequenceB)));
    }

    [Fact]
    public void Eval_Characters()
    {
        Assert.Equal(3, HammingDistance.Eval("karolin".AsEnumerable(), "kathrin".AsEnumerable()));
    }

    [Fact]
    public void Eval_CustomComparer()
    {
        Assert.Equal(0, HammingDistance.Eval(
            new[] { "A", "B" }.AsEnumerable(),
            new[] { "a", "b" }.AsEnumerable(),
            StringComparer.OrdinalIgnoreCase));
    }

    [Fact]
    public void Eval_InconsistentLengthThrows()
    {
        Assert.Throws<ArgumentException>(() =>
            HammingDistance.Eval(new ReadOnlySpan<string>(s_sequenceA), new ReadOnlySpan<string>(s_shorter)));
        Assert.Throws<ArgumentException>(() =>
            HammingDistance.Eval(s_sequenceA.AsEnumerable(), s_shorter.AsEnumerable()));
    }
}
