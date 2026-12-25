using Xunit;

namespace SMath;

public class SummationAndProductTests
{
    [Fact]
    public void Eval_BeyondTheRange_Throws()
    {
        int[] numbers = [int.MaxValue, 2];

        Assert.Throws<OverflowException>(() => Summation.Eval<int>(numbers.AsSpan()));
        Assert.Throws<OverflowException>(() => Summation.Eval(numbers.AsEnumerable()));
        Assert.Throws<OverflowException>(() => Product.Eval<int>(numbers.AsSpan()));
        Assert.Throws<OverflowException>(() => Product.Eval(numbers.AsEnumerable()));
    }
}
