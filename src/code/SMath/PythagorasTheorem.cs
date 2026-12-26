using System.Numerics;
using System.Runtime.CompilerServices;

namespace SMath;

/// <summary>
/// Pythagoras Theorem
/// <a href="https://en.wikipedia.org/wiki/Pythagorean_theorem">Wikipedia</a>
/// </summary>
/// <remarks>
/// The legs are squared without scaling, which is fast but leaves the range of a <see langword="float"/> for legs beyond about 1e19.
/// Use <c>N.Hypot</c> where such legs may come.
/// </remarks>
public static class PT
{
    /// <summary> Calculate length of hypotenuse of a right-angled triangle. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Hypotenuse<N>(N leg1, N leg2)
        where N : IRootFunctions<N>
        => N.Sqrt((leg1 * leg1) + (leg2 * leg2));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Hypotenuse<N>((N First, N Second) legs)
        where N : IRootFunctions<N>
        => N.Sqrt((legs.First * legs.First) + (legs.Second * legs.Second));

    /// <summary> Calculate length of leg of a right-angled triangle. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Leg<N>(N hypotenuse, N otherLeg)
        where N : IRootFunctions<N>
        // the product form keeps the precision for a leg close to the hypotenuse
        => N.Sqrt((hypotenuse - otherLeg) * (hypotenuse + otherLeg));

    /// <summary> Calculate length of hypotenuse of a right-angled triangle like object. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Hypotenuse<N>(N leg1, N leg2, N leg3)
        where N : IRootFunctions<N>
        => N.Sqrt((leg1 * leg1) + (leg2 * leg2) + (leg3 * leg3));

    /// <summary> Calculate length of hypotenuse of a right-angled triangle like object. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Hypotenuse<N>((N First, N Second, N Third) legs)
        where N : IRootFunctions<N>
        => N.Sqrt((legs.First * legs.First) + (legs.Second * legs.Second) + (legs.Third * legs.Third));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Leg<N>(N hypotenuse, N otherLeg1, N otherLeg2)
        where N : IRootFunctions<N>
        => N.Sqrt((hypotenuse * hypotenuse) - (otherLeg1 * otherLeg1) - (otherLeg2 * otherLeg2));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Hypotenuse<N>(N leg1, N leg2, N leg3, N leg4)
        where N : IRootFunctions<N>
        => N.Sqrt((leg1 * leg1) + (leg2 * leg2) + (leg3 * leg3) + (leg4 * leg4));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Leg<N>(N hypotenuse, N otherLeg1, N otherLeg2, N otherLeg3)
        where N : IRootFunctions<N>
        => N.Sqrt((hypotenuse * hypotenuse) - (otherLeg1 * otherLeg1) - (otherLeg2 * otherLeg2) - (otherLeg3 * otherLeg3));

    /// <summary>
    /// Law of cosines
    /// <a href="https://en.wikipedia.org/wiki/Law_of_cosines">Wikipedia</a>
    /// </summary>
    /// <remarks>
    /// Evaluated as <c>sqrt((a1 - a2)^2 + 4 * a1 * a2 * sin(angle / 2)^2)</c>, which equals it. The textbook form cancels
    /// for a small angle, down to the root of a negative number.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Cosine<N>(N a1, N a2, N angle)
        where N : IRootFunctions<N>, ITrigonometricFunctions<N>
    {
        var difference = a1 - a2;
        var two = N.CreateChecked(2);
        var chord = two * N.Sin(angle / two);

        return N.Sqrt((difference * difference) + (chord * a1 * (chord * a2)));
    }
}
