using System.Numerics;

namespace SMath.Geometry3D;

/// <summary>Spherical cap of a sphere (curved surface without base).</summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Spherical_cap">Wikipedia</a>
/// <a href="https://mathworld.wolfram.com/SphericalCap.html">Wolfram MathWorld</a>
/// </remarks>
public static class SphereCap
{
    public static N CapHeight<N>(N radius, N capRadius)
        where N : IRootFunctions<N>
        => Height.FromCapRadius(radius, capRadius);

    public static N CapHeightFromCapAngle<N>(N radius, N capAngle)
        where N : ITrigonometricFunctions<N>
        => Height.FromCapAngle(radius, capAngle);

    public static N CapRadiusFromCapHeight<N>(N radius, N capHeight)
        where N : IRootFunctions<N>
        => CapRadius.FromCapHeight(radius, capHeight);

    public static N CapRadiusFromCapAngle<N>(N radius, N capAngle)
        where N : ITrigonometricFunctions<N>
        => CapRadius.FromCapAngle(radius, capAngle);

    public static N RadiusFromCapHeightAndCapRadius<N>(N capHeight, N capRadius)
        where N : INumberBase<N>
        => Radius.FromCapHeightAndCapRadius(capHeight, capRadius);

    public static N CapAngleFromCapRadius<N>(N radius, N capRadius)
        where N : ITrigonometricFunctions<N>
        => CapAngle.FromCapRadius(radius, capRadius);

    public static N CapAngleFromCapHeight<N>(N radius, N capHeight)
        where N : ITrigonometricFunctions<N>
        => CapAngle.FromCapHeight(radius, capHeight);

    /// <summary> Surface area (without base) </summary>
    public static N SurfaceArea<N>(N radius, N capHeight)
        where N : IFloatingPointConstants<N>
        => Surface.Area.FromCapHeight(radius, capHeight);

    /// <summary> Surface area (without base) </summary>
    public static N SurfaceAreaByCapRadius<N>(N capHeight, N capRadius)
        where N : IFloatingPointConstants<N>
        => Surface.Area.FromCapRadius(capHeight, capRadius);

    /// <summary> Surface area (without base) </summary>
    public static N SurfaceAreaByPolarAngle<N>(N radius, N polarAngle)
        where N : IFloatingPointConstants<N>, ITrigonometricFunctions<N>
        => Surface.Area.FromPolarAngle(radius, polarAngle);

    /// <summary>Height of a spherical cap.</summary>
    public static class Height
    {
        public static N FromCapRadius<N>(N radius, N capRadius)
            where N : IRootFunctions<N>
            // r - sqrt(r^2 - a^2) as a quotient, which does not cancel for a flat cap
            => capRadius == N.Zero ? N.Zero : capRadius * capRadius / (radius + PT.Leg(radius, capRadius));

        public static N FromCapAngle<N>(N radius, N capAngle)
            where N : ITrigonometricFunctions<N>
            => Geometry2D.Circle.Segment.Sagitta.FromAngle(radius, N.CreateTruncating(2) * capAngle);
    }

    /// <summary>Base radius (cap radius) of a spherical cap.</summary>
    public static class CapRadius
    {
        public static N FromCapHeight<N>(N radius, N capHeight)
            where N : IRootFunctions<N>
            // the product form keeps the precision for a flat cap
            => N.Sqrt(capHeight * ((N.CreateTruncating(2) * radius) - capHeight));

        public static N FromCapAngle<N>(N radius, N capAngle)
            where N : ITrigonometricFunctions<N>
            => N.Sin(capAngle) * radius;
    }

    /// <summary>Radius of the sphere containing the cap.</summary>
    public static class Radius
    {
        public static N FromCapHeightAndCapRadius<N>(N capHeight, N capRadius)
            where N : INumberBase<N>
            => ((capHeight * capHeight) + (capRadius * capRadius)) / (N.CreateChecked(2) * capHeight);
    }

    /// <summary>Cap angle (polar angle) of a spherical cap.</summary>
    public static class CapAngle
    {
        public static N FromCapRadius<N>(N radius, N capRadius)
            where N : ITrigonometricFunctions<N>
            => N.Asin(capRadius / radius);

        public static N FromCapHeight<N>(N radius, N capHeight)
            where N : ITrigonometricFunctions<N>
            => N.Acos(N.One - (capHeight / radius));
    }

    /// <summary>Surface of a spherical cap (excluding base).</summary>
    public static class Surface
    {
        /// <summary>Surface area of a spherical cap (excluding base).</summary>
        public static class Area
        {
            public static N FromCapHeight<N>(N radius, N capHeight)
                where N : IFloatingPointConstants<N>
                => N.CreateChecked(2) * N.Pi * radius * capHeight;

            public static N FromCapRadius<N>(N capHeight, N capRadius)
                where N : IFloatingPointConstants<N>
                => N.Pi * ((capHeight * capHeight) + (capRadius * capRadius));

            public static N FromPolarAngle<N>(N radius, N polarAngle)
                where N : IFloatingPointConstants<N>, ITrigonometricFunctions<N>
                => FromCapHeight(radius, Height.FromCapAngle(radius, polarAngle));
        }

        /// <summary>Points on the surface of a spherical cap around the +z axis.</summary>
        public static class Points
        {
            /// <summary>
            /// Enumerating points on a golden angle spiral from the pole of the cap on the +z axis to its rim,
            /// at an equal surface area per step. A cap angle of pi covers the whole sphere.
            /// </summary>
            /// <param name="radius"> Radius of the sphere. </param>
            /// <param name="capAngle"> Polar angle of the rim of the cap. </param>
            /// <param name="count"> Number of points. The first one sits on the pole, from two points on the last one sits on the rim. </param>
            public static IEnumerable<(N X, N Y, N Z)> Spiral<N>(N radius, N capAngle, int count)
                where N : IFloatingPointIeee754<N>
            {
                N heightStep = count > 1 ? Height.FromCapAngle(N.One, capAngle) / N.CreateTruncating(count - 1) : N.Zero;
                N goldenAngle = N.Pi * (N.CreateChecked(3) - N.Sqrt(N.CreateChecked(5)));
                for (int k = 0; k < count; k++)
                {
                    N step = N.CreateTruncating(k);
                    N cosPolar = N.Clamp(N.One - (heightStep * step), -N.One, N.One);
                    N sinPolar = PT.Leg(N.One, cosPolar);
                    N azimuth = step * goldenAngle;
                    yield return (radius * sinPolar * N.Cos(azimuth), radius * sinPolar * N.Sin(azimuth), radius * cosPolar);
                }
            }
        }
    }
}
