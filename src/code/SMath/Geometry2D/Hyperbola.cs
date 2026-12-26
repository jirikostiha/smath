using System.Numerics;

namespace SMath.Geometry2D;

/// <summary>
/// Hyperbola in the canonical position, centered in the origin with its transverse axis
/// aligned with the x axis. It is fully determined by the major (transverse) semi-axis
/// and the minor (conjugate) semi-axis.
/// </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Hyperbola">Wikipedia</a>
/// <a href="https://mathworld.wolfram.com/Hyperbola.html">Wolfram Mathworld</a>
/// </remarks>
public static class Hyperbola
{
    public static string SymmetryGroup => "D2";

    public static string PlainTextEquation => "x^2/a^2 - y^2/b^2 = 1";

    /// <summary>Eccentricity of a hyperbola. It is always greater than one.</summary>
    public static class Eccentricity
    {
        public static N FromRadius<N>(N majorRadius, N minorRadius)
            where N : IRootFunctions<N>
            => N.Sqrt(N.One + (minorRadius * minorRadius) / (majorRadius * majorRadius));
    }

    /// <summary> Ratio of the minor to the major radius of a hyperbola, sqrt(e^2 - 1). </summary>
    public static class AxisRatio
    {
        // the product form keeps the precision for an eccentricity close to 1
        public static N FromEccentricity<N>(N eccentricity)
            where N : IRootFunctions<N>
            => N.Sqrt((eccentricity - N.One) * (eccentricity + N.One));
    }

    /// <summary>Linear eccentricity of a hyperbola, the distance between the center and a focus.</summary>
    public static class LinearEccentricity
    {
        public static N FromRadius<N>(N majorRadius, N minorRadius)
            where N : IRootFunctions<N>
            => PT.Hypotenuse(majorRadius, minorRadius);
    }

    /// <summary>Parameter of a hyperbola.</summary>
    public static class Parameter
    {
        public static N FromRadius<N>(N radius1, N radius2)
            where N : INumberBase<N>
            => radius2 * radius2 / radius1;
    }

    /// <summary>Semi-latus rectum of a hyperbola.</summary>
    public static class SemiLatusRectum
    {
        /// <summary>
        /// Length of the semi-latus rectum of a hyperbola, the distance between a focus and the
        /// hyperbola measured along the line perpendicular to the transverse axis.
        /// </summary>
        public static class Length
        {
            public static N FromRadius<N>(N majorRadius, N minorRadius)
                where N : IDivisionOperators<N, N, N>, IMultiplyOperators<N, N, N>
                => minorRadius * minorRadius / majorRadius;
        }
    }

    /// <summary>Vertices of a hyperbola, the two points where it meets its transverse axis.</summary>
    public static class Vertex
    {
        public static ((N X, N Y) Point1, (N X, N Y) Point2) FromRadius<N>(N majorRadius)
            where N : INumberBase<N>
            => ((majorRadius, N.Zero), (-majorRadius, N.Zero));
    }

    /// <summary>
    /// Foci of a hyperbola. The two points on the transverse axis whose distances from every
    /// point of the hyperbola differ by twice the major radius.
    /// </summary>
    public static class Focus
    {
        public static ((N X, N Y) Point1, (N X, N Y) Point2) FromRadius<N>(N majorRadius, N minorRadius)
            where N : IRootFunctions<N>
        {
            var linearEccentricity = LinearEccentricity.FromRadius(majorRadius, minorRadius);
            return ((linearEccentricity, N.Zero), (-linearEccentricity, N.Zero));
        }
    }

    /// <summary>
    /// Directrices of a hyperbola in general form. The two lines perpendicular to the transverse
    /// axis at the distance <c>a^2/c</c> from the center.
    /// </summary>
    public static class Directrix
    {
        public static ((N A, N B, N C) Line1, (N A, N B, N C) Line2) FromRadius<N>(N majorRadius, N minorRadius)
            where N : IRootFunctions<N>
        {
            var distance = majorRadius * majorRadius / LinearEccentricity.FromRadius(majorRadius, minorRadius);
            return ((N.One, N.Zero, -distance), (N.One, N.Zero, distance));
        }
    }

    /// <summary>
    /// Asymptotes of a hyperbola in general form. The two lines <c>y = +-(b/a)*x</c> the branches
    /// of the hyperbola approach without ever touching them.
    /// </summary>
    public static class Asymptote
    {
        public static ((N A, N B, N C) Line1, (N A, N B, N C) Line2) FromRadius<N>(N majorRadius, N minorRadius)
            where N : INumberBase<N>
            => ((minorRadius, -majorRadius, N.Zero), (minorRadius, majorRadius, N.Zero));

        /// <summary>
        /// Polar angle of the asymptote seen from the focus inside the branch, the limit of <see cref="Hyperbola.PolarAngle"/>,
        /// <c>acos(-1/e)</c>.
        /// </summary>
        /// <remarks> Between pi/2 and pi; the true anomaly of the asymptote in astronomy. </remarks>
        public static class PolarAngle
        {
            public static N FromEccentricity<N>(N eccentricity)
                where N : ITrigonometricFunctions<N>
                => N.Acos(-N.One / eccentricity);
        }
    }

    /// <summary>
    /// Polar angle of a point of a branch seen from the focus inside it, measured from the direction of the vertex, the true
    /// anomaly in astronomy. As in <see cref="Conic"/>, the vertex lies on the positive x axis from the focus, so the point of
    /// the hyperbolic parametric angle t lies at (a * (e - cosh(t)), b * sinh(t)) from the focus.
    /// </summary>
    public static class PolarAngle
    {
        /// <summary>
        /// From the hyperbolic parametric angle t of the point (a * cosh(t), b * sinh(t)),
        /// <c>2 * atan(sqrt((e + 1) / (e - 1)) * tanh(t/2))</c>.
        /// </summary>
        /// <remarks>
        /// The result is in the open interval between the polar angles of the asymptotes, see <see cref="Asymptote.PolarAngle"/>.
        /// <a href="https://en.wikipedia.org/wiki/Hyperbolic_trajectory">Wikipedia</a>
        /// </remarks>
        /// <param name="eccentricity"> Eccentricity, e &gt; 1. </param>
        /// <param name="parametricAngle"> Hyperbolic parametric angle. </param>
        public static N FromParametricAngle<N>(N eccentricity, N parametricAngle)
            where N : IFloatingPointIeee754<N>
            => N.CreateTruncating(2) * N.Atan(HalfAngleRatio(eccentricity) * N.Tanh(parametricAngle / N.CreateTruncating(2)));
    }

    /// <summary>
    /// Hyperbolic parametric angle t of a point (a * cosh(t), b * sinh(t)) of the right branch, the hyperbolic anomaly in
    /// astronomy. Positive on the side of the positive polar angles, see <see cref="PolarAngle"/>.
    /// </summary>
    public static class ParametricAngle
    {
        /// <summary>
        /// From the polar angle seen from the focus inside the branch, the inverse of <see cref="PolarAngle.FromParametricAngle{N}"/>,
        /// <c>2 * atanh(sqrt((e - 1) / (e + 1)) * tan(theta/2))</c>.
        /// </summary>
        /// <remarks> NaN for a polar angle beyond the asymptotes, which no point of the branch reaches. </remarks>
        /// <param name="eccentricity"> Eccentricity, e &gt; 1. </param>
        /// <param name="polarAngle"> Polar angle in radians. </param>
        public static N FromPolarAngle<N>(N eccentricity, N polarAngle)
            where N : IFloatingPointIeee754<N>
            => N.CreateTruncating(2) * N.Atanh(N.Tan(polarAngle / N.CreateTruncating(2)) / HalfAngleRatio(eccentricity));
    }

    // sqrt((e + 1) / (e - 1)), the ratio of tan(theta/2) to tanh(t/2)
    private static N HalfAngleRatio<N>(N eccentricity)
        where N : IRootFunctions<N>
        => N.Sqrt((eccentricity + N.One) / (eccentricity - N.One));

    /// <summary> Distance of a point of a branch from the focus inside it. </summary>
    public static class FocalDistance
    {
        /// <summary> From the hyperbolic parametric angle t of the point (a * cosh(t), b * sinh(t)), a * (e * cosh(t) - 1). </summary>
        /// <remarks> The distance is a * (e - 1) at the vertex. </remarks>
        public static N FromParametricAngle<N>(N majorRadius, N eccentricity, N parametricAngle)
            where N : IHyperbolicFunctions<N>
            => majorRadius * (eccentricity * N.Cosh(parametricAngle) - N.One);
    }

    /// <summary>Point on a hyperbola.</summary>
    public static class Point
    {
        /// <summary>
        /// y coordinate of a point on the upper half of a hyperbola from its x coordinate.
        /// The lower half is its negation.
        /// </summary>
        public static N YFromX<N>(N majorRadius, N minorRadius, N x)
            where N : IRootFunctions<N>
            // the product form keeps the precision close to the vertex
            => minorRadius * N.Sqrt((x - majorRadius) / majorRadius * ((x + majorRadius) / majorRadius));

        /// <summary>Point on the upper half of a hyperbola from its x coordinate.</summary>
        public static (N X, N Y) FromX<N>(N majorRadius, N minorRadius, N x)
            where N : IRootFunctions<N>
            => (x, YFromX(majorRadius, minorRadius, x));
    }
}
