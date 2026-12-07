using System.Numerics;

namespace SMath.Geometry2D;

/// <summary>
/// Conic section in the focal polar form <c>r = p / (1 + e * cos(theta))</c>, with a focus in the origin and the vertex
/// nearest to it on the positive x axis. It is fully determined by the semi-latus rectum p and the eccentricity e:
/// a circle for e = 0, an ellipse for 0 &lt; e &lt; 1, a parabola for e = 1 and the branch of a hyperbola around the
/// focus for e &gt; 1.
/// </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Conic_section#Polar_coordinates">Wikipedia</a>
/// <a href="https://mathworld.wolfram.com/ConicSection.html">Wolfram Mathworld</a>
/// The polar angle is measured from the nearest vertex; it is the true anomaly in astronomy.
/// </remarks>
public static class Conic
{
    public static string PlainTextEquation => "r = p / (1 + e*cos(theta))";

    /// <summary> Semi-latus rectum p, the distance from the focus to the conic perpendicular to the axis. </summary>
    public static class SemiLatusRectum
    {
        /// <summary> Length of the semi-latus rectum. </summary>
        public static class Length
        {
            /// <summary> From the signed semi-major axis and the eccentricity, <c>a * (1 - e^2)</c>. </summary>
            /// <remarks>
            /// The signed semi-major axis is <c>a = p / (1 - e^2)</c>: the major radius of an ellipse, the negated major radius
            /// of a hyperbola. A parabola has an infinite one and needs the semi-latus rectum given directly.
            /// Evaluated as <c>a * (1 - e) * (1 + e)</c>, which keeps the relative precision for an eccentricity close to 1.
            /// </remarks>
            public static N FromSemiMajorAxis<N>(N semiMajorAxis, N eccentricity)
                where N : INumberBase<N>
                => semiMajorAxis * (N.One - eccentricity) * (N.One + eccentricity);
        }
    }

    /// <summary> Distance of a point of a conic from the focus in the origin. </summary>
    public static class FocalDistance
    {
        /// <summary> From the polar angle of the point, <c>p / (1 + e * cos(theta))</c>. </summary>
        /// <remarks> A hyperbola reaches only the polar angles where the denominator is positive, a parabola all but pi. </remarks>
        public static N FromPolarAngle<N>(N semiLatusRectum, N eccentricity, N polarAngle)
            where N : ITrigonometricFunctions<N>
            => semiLatusRectum / (N.One + eccentricity * N.Cos(polarAngle));
    }

    /// <summary> Tangent line of a conic. </summary>
    public static class TangentLine
    {
        /// <summary>
        /// Angle of the tangent above the perpendicular to the focal radius, <c>atan2(e * sin(theta), 1 + e * cos(theta))</c>,
        /// positive where the distance from the focus grows with the polar angle.
        /// </summary>
        /// <remarks>
        /// The complement of the angle psi between the tangent and the focal radius, <c>tan(psi) = r / (dr/dtheta)</c>, evaluated
        /// directly so that a small angle keeps its relative precision; the flight path angle in astronomy. It is zero at the
        /// vertices and everywhere on a circle, and half the polar angle on a parabola.
        /// <a href="https://en.wikipedia.org/wiki/Tangential_angle">Wikipedia</a>
        /// </remarks>
        public static class Elevation
        {
            /// <returns> Angle in radians, in (-pi/2, pi/2) on the reachable part of the conic. </returns>
            public static N FromPolarAngle<N>(N eccentricity, N polarAngle)
                where N : IFloatingPointIeee754<N>
            {
                (N sin, N cos) = N.SinCos(polarAngle);
                return N.Atan2(eccentricity * sin, N.One + eccentricity * cos);
            }
        }
    }
}
