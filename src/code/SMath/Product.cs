using System.Numerics;

namespace SMath;

/// <summary>Product.</summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Product_(mathematics)">Wikipedia</a>
/// <a href="https://en.wikipedia.org/wiki/Empty_product">Wikipedia</a>
/// </remarks>
public static class Product
{
    /// <exception cref="OverflowException"> An integer product does not fit into the type. </exception>
    public static N Eval<N>(IEnumerable<N> factors)
        where N : INumberBase<N>
    {
        N product = N.One;
        foreach (var number in factors)
            product = checked(product * number);

        return product;
    }

    public static N Eval<N, NInt>(IEnumerable<N> factors, out NInt count)
        where N : INumberBase<N>
        where NInt : IBinaryInteger<NInt>
    {
        N product = N.One;
        count = NInt.Zero;
        foreach (var number in factors)
        {
            product = checked(product * number);
            checked { count++; }
        }

        return product;
    }

    public static N Eval<N>(ReadOnlySpan<N> factors)
        where N : INumberBase<N>
    {
        N product = N.One;
        foreach (var number in factors)
            product = checked(product * number);

        return product;
    }

    public static N Eval<N, NInt>(ReadOnlySpan<N> factors, out NInt count)
        where N : INumberBase<N>
        where NInt : IBinaryInteger<NInt>
    {
        N product = N.One;
        count = NInt.CreateChecked(factors.Length);
        foreach (var number in factors)
            product = checked(product * number);

        return product;
    }
}
