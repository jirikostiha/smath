using System.Numerics;

namespace SMath.Geometry2D;

/// <summary>Ellipse.</summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Ellipse">Wikipedia</a>
/// <a href="https://mathworld.wolfram.com/Ellipse.html">Wolfram Mathworld</a>
/// </remarks>
public static class Ellipse
{
    /// <summary>Eccentricity of an ellipse.</summary>
    public static class Eccentricity
    {
        // the product form keeps the precision for an ellipse close to a circle
        public static N FromRadius<N>(N majorRadius, N minorRadius)
            where N : IRootFunctions<N>
            => N.Sqrt((majorRadius - minorRadius) / majorRadius * ((majorRadius + minorRadius) / majorRadius));
    }

    /// <summary> Ratio of the minor to the major radius of an ellipse, sqrt(1 - e^2). </summary>
    public static class AxisRatio
    {
        // the product form keeps the precision for an eccentricity close to 1
        public static N FromEccentricity<N>(N eccentricity)
            where N : IRootFunctions<N>
            => N.Sqrt((N.One - eccentricity) * (N.One + eccentricity));
    }

    /// <summary>Linear eccentricity of an ellipse.</summary>
    public static class LinearEccentricity
    {
        public static N FromRadius<N>(N majorRadius, N minorRadius)
            where N : IRootFunctions<N>
            => PT.Leg(majorRadius, minorRadius);
    }

    /// <summary>Parameter of an ellipse.</summary>
    public static class Parameter
    {
        public static N FromRadius<N>(N radius1, N radius2)
            where N : INumberBase<N>
            => radius2 * radius2 / radius1;
    }

    /// <summary>Semi-Latus Rectum of an ellipse.</summary>
    public static class SemiLatusRectum
    {
        /// <summary>Length of semi-latus rectum of an ellipse.</summary>
        public static class Length
        {
            public static N FromRadius<N>(N majorRadius, N minorRadius)
                where N : IDivisionOperators<N, N, N>, IMultiplyOperators<N, N, N>
                => minorRadius * minorRadius / majorRadius;
        }
    }

    /// <summary>
    /// Polar angle of a point of an ellipse seen from the focus on the positive x axis, measured from the direction of the
    /// nearest vertex, the true anomaly in astronomy.
    /// </summary>
    public static class PolarAngle
    {
        /// <summary>
        /// From the parametric angle t of the point (a * cos(t), b * sin(t)),
        /// <c>t + 2 * atan2(beta * sin(t), 1 - beta * cos(t))</c> with <c>beta = e / (1 + sqrt(1 - e^2))</c>.
        /// </summary>
        /// <remarks>
        /// Equivalent to <c>tan(theta/2) = sqrt((1 + e) / (1 - e)) * tan(t/2)</c>, in a form that differs from the parametric angle
        /// by less than pi, so the result stays in the same turn as the parametric angle and is continuous in it.
        /// <a href="https://en.wikipedia.org/wiki/True_anomaly#From_the_eccentric_anomaly">Wikipedia</a>
        /// </remarks>
        /// <param name="eccentricity"> Eccentricity, 0 &lt;= e &lt; 1. </param>
        /// <param name="parametricAngle"> Parametric angle in radians. </param>
        public static N FromParametricAngle<N>(N eccentricity, N parametricAngle)
            where N : IFloatingPointIeee754<N>
        {
            N beta = HalfAngleRatio(eccentricity);
            (N sin, N cos) = N.SinCos(parametricAngle);
            return parametricAngle + N.CreateTruncating(2) * N.Atan2(beta * sin, N.One - beta * cos);
        }
    }

    /// <summary> Parametric angle t of a point (a * cos(t), b * sin(t)) of an ellipse, the eccentric anomaly in astronomy. </summary>
    public static class ParametricAngle
    {
        /// <summary>
        /// From the polar angle seen from the focus on the positive x axis, the inverse of <see cref="PolarAngle.FromParametricAngle{N}"/>,
        /// <c>theta - 2 * atan2(beta * sin(theta), 1 + beta * cos(theta))</c> with <c>beta = e / (1 + sqrt(1 - e^2))</c>.
        /// </summary>
        /// <remarks> The result stays in the same turn as the polar angle and is continuous in it. </remarks>
        /// <param name="eccentricity"> Eccentricity, 0 &lt;= e &lt; 1. </param>
        /// <param name="polarAngle"> Polar angle in radians. </param>
        public static N FromPolarAngle<N>(N eccentricity, N polarAngle)
            where N : IFloatingPointIeee754<N>
        {
            N beta = HalfAngleRatio(eccentricity);
            (N sin, N cos) = N.SinCos(polarAngle);
            return polarAngle - N.CreateTruncating(2) * N.Atan2(beta * sin, N.One + beta * cos);
        }
    }

    // beta = e / (1 + sqrt(1 - e^2)), below 1 for every eccentricity of an ellipse
    private static N HalfAngleRatio<N>(N eccentricity)
        where N : IRootFunctions<N>
        => eccentricity / (N.One + AxisRatio.FromEccentricity(eccentricity));

    /// <summary> Distance of a point of an ellipse from the focus on the positive x axis. </summary>
    public static class FocalDistance
    {
        /// <summary> From the parametric angle t of the point (a * cos(t), b * sin(t)), a * (1 - e * cos(t)). </summary>
        /// <remarks>
        /// The parametric angle is the eccentric anomaly in astronomy. The distance is a * (1 - e) at the vertex on the
        /// positive x axis and a * (1 + e) at the opposite one.
        /// </remarks>
        public static N FromParametricAngle<N>(N majorRadius, N eccentricity, N parametricAngle)
            where N : ITrigonometricFunctions<N>
            => majorRadius * (N.One - eccentricity * N.Cos(parametricAngle));
    }

    /// <summary>Perimeter or curve or outline of an ellipse.</summary>
    public static class Perimeter
    {
        /// <summary>Circumference of an ellipse.</summary>
        /// <remarks>
        /// The circumference of an ellipse has no closed form, this is Ramanujan's second
        /// approximation pi * (a+b) * (1 + 3*h / (10 + sqrt(4 - 3*h))), where h is
        /// ((a-b)/(a+b))^2. It is exact for a circle and stays below a tenth of a percent
        /// of relative error even for very flat ellipses.
        /// <a href="https://en.wikipedia.org/wiki/Ellipse#Circumference">Wikipedia</a>
        /// </remarks>
        public static class Length
        {
            public static N FromRadius<N>(N radius1, N radius2)
                where N : IRootFunctions<N>
            {
                var sum = radius1 + radius2;
                if (N.IsZero(sum))
                    return N.Zero;

                var three = N.CreateChecked(3);
                var difference = radius1 - radius2;
                var h = difference * difference / (sum * sum);

                return N.Pi * sum * (N.One
                    + three * h / (N.CreateChecked(10) + N.Sqrt(N.CreateChecked(4) - three * h)));
            }
        }
    }

    /// <summary>Enclosed plane region of an ellipse.</summary>
    public static class Region
    {
        /// <summary>Enclosed plane region area of an ellipse.</summary>
        public static class Area
        {
            public static N FromRadius<N>(N majorRadius, N minorRadius)
                where N : IFloatingPoint<N>
                => N.Pi * majorRadius * minorRadius;
        }
    }
}
