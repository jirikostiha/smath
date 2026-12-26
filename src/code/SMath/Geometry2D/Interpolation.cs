using System.Numerics;
using System.Runtime.CompilerServices;

namespace SMath.Geometry2D;

/// <summary>Interpolation and easing of scalars and points in two dimensions.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Interpolation">Wikipedia</a></remarks>
public static class Interpolation
{
    /// <summary>Linear interpolation.</summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Linear_interpolation">Wikipedia</a></remarks>
    public static class Linear
    {
        /// <summary>Value at a parameter between two values. Parameter 0 gives the first, 1 the second value.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static N Eval<N>(N from, N to, N t)
            where N : INumberBase<N>
            => from + ((to - from) * t);

        /// <summary>Point at a parameter between two points. Parameter 0 gives the first, 1 the second point.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static (N X, N Y) Point<N>((N X, N Y) from, (N X, N Y) to, N t)
            where N : INumberBase<N>
            => (Eval(from.X, to.X, t), Eval(from.Y, to.Y, t));

        /// <summary>Parameter of a value between two values. It is the inverse of <see cref="Eval{N}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static N Parameter<N>(N from, N to, N value)
            where N : INumberBase<N>
            => (value - from) / (to - from);

        /// <summary>Remap a value from one range to another one.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static N Remap<N>(N fromStart, N fromEnd, N toStart, N toEnd, N value)
            where N : INumberBase<N>
            => Eval(toStart, toEnd, Parameter(fromStart, fromEnd, value));
    }

    /// <summary>
    /// Monotone cubic interpolation through given points: between two points it rises or falls only as far as they do, and
    /// its slope is continuous. Piecewise cubic Hermite interpolation with slopes that meet the condition of Fritsch and Carlson.
    /// </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Monotone_cubic_interpolation">Wikipedia</a></remarks>
    public static class MonotoneCubic
    {
        /// <summary>Slopes of the curve at its points, the input of <see cref="Eval{N}"/>.</summary>
        /// <param name="x"> Increasing abscissas of the points, at least two. </param>
        /// <param name="y"> Ordinates of the points, one for each abscissa. </param>
        /// <param name="slopes"> Receives the slope at each point. </param>
        /// <exception cref="ArgumentException"> There are fewer than two points, the counts differ or <paramref name="slopes"/> is too short. </exception>
        /// <exception cref="ArgumentOutOfRangeException"> The abscissas do not increase. </exception>
        public static void Slopes<N>(ReadOnlySpan<N> x, ReadOnlySpan<N> y, Span<N> slopes)
            where N : IFloatingPoint<N>
        {
            ThrowIfNotPoints(x, y);
            if (slopes.Length < x.Length)
                throw new ArgumentException("Destination is too short.", nameof(slopes));

            for (var i = 1; i < x.Length; i++)
                ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(x[i], x[i - 1], nameof(x));

            var last = x.Length - 1;
            if (last == 1)
            {
                slopes[0] = slopes[1] = Secant(x, y, 0);
                return;
            }

            var two = N.CreateChecked(2);
            for (var i = 1; i < last; i++)
            {
                var width = x[i] - x[i - 1];
                var nextWidth = x[i + 1] - x[i];
                var secant = Secant(x, y, i - 1);
                var nextSecant = Secant(x, y, i);

                // a turning point gets a flat tangent, which is what keeps the curve from overshooting
                if (AreNotOfSameSign(secant, nextSecant))
                {
                    slopes[i] = N.Zero;
                }
                else
                {
                    var weight = (two * nextWidth) + width;
                    var nextWeight = nextWidth + (two * width);
                    slopes[i] = (weight + nextWeight) / ((weight / secant) + (nextWeight / nextSecant));
                }
            }

            slopes[0] = EndSlope(x[1] - x[0], x[2] - x[1], Secant(x, y, 0), Secant(x, y, 1));
            slopes[last] = EndSlope(x[last] - x[last - 1], x[last - 1] - x[last - 2], Secant(x, y, last - 1), Secant(x, y, last - 2));
        }

        /// <summary>Ordinate of the curve. Outside the points it continues as a straight line with the slope of the nearest end.</summary>
        /// <param name="value"> Abscissa to evaluate the curve at. </param>
        /// <param name="x"> Increasing abscissas of the points, at least two. </param>
        /// <param name="y"> Ordinates of the points, one for each abscissa. </param>
        /// <param name="slopes"> Slopes at the points from <see cref="Slopes{N}"/>. </param>
        /// <exception cref="ArgumentException"> There are fewer than two points or the counts differ. </exception>
        public static N Eval<N>(N value, ReadOnlySpan<N> x, ReadOnlySpan<N> y, ReadOnlySpan<N> slopes)
            where N : IFloatingPoint<N>
        {
            ThrowIfNotPoints(x, y);
            if (slopes.Length != x.Length)
                throw new ArgumentException("Abscissas and slopes must have the same count.", nameof(slopes));

            // the search has no place for NaN, the straight line carries it to the result
            if (value <= x[0] || N.IsNaN(value))
                return y[0] + (slopes[0] * (value - x[0]));
            if (value >= x[^1])
                return y[^1] + (slopes[^1] * (value - x[^1]));

            var i = x.BinarySearch<N, N>(value);
            if (i < 0)
                i = ~i - 1;

            var two = N.CreateChecked(2);
            var three = N.CreateChecked(3);
            var width = x[i + 1] - x[i];
            var t = (value - x[i]) / width;
            var t2 = t * t;
            var t3 = t2 * t;

            return (((two * t3) - (three * t2) + N.One) * y[i])
                + ((t3 - (two * t2) + t) * width * slopes[i])
                + (((-two * t3) + (three * t2)) * y[i + 1])
                + ((t3 - t2) * width * slopes[i + 1]);
        }

        private static void ThrowIfNotPoints<N>(ReadOnlySpan<N> x, ReadOnlySpan<N> y)
        {
            if (x.Length < 2)
                throw new ArgumentException("At least two points are required.", nameof(x));
            if (y.Length != x.Length)
                throw new ArgumentException("Abscissas and ordinates must have the same count.", nameof(y));
        }

        // slope of the straight line from a point to the next one
        private static N Secant<N>(ReadOnlySpan<N> x, ReadOnlySpan<N> y, int index)
            where N : IFloatingPoint<N>
            => (y[index + 1] - y[index]) / (x[index + 1] - x[index]);

        // the sign of the product, which would underflow to zero for small slopes
        private static bool AreNotOfSameSign<N>(N slope1, N slope2)
            where N : IFloatingPoint<N>
            => (slope1 <= N.Zero && slope2 >= N.Zero) || (slope1 >= N.Zero && slope2 <= N.Zero);

        // three point estimate at an end, kept from reversing the direction or overshooting the nearest secant
        private static N EndSlope<N>(N width, N nextWidth, N secant, N nextSecant)
            where N : IFloatingPoint<N>
        {
            var three = N.CreateChecked(3);
            var slope = ((((N.One + N.One) * width) + nextWidth) * secant - (width * nextSecant)) / (width + nextWidth);
            if (AreNotOfSameSign(slope, secant))
                return N.Zero;

            return AreNotOfSameSign(secant, nextSecant) && N.Abs(slope) > three * N.Abs(secant)
                ? three * secant
                : slope;
        }
    }

    /// <summary>Bilinear interpolation over the four corners of a unit square.</summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Bilinear_interpolation">Wikipedia</a></remarks>
    public static class Bilinear
    {
        /// <summary>Value at a point of a unit square determined by the values in its corners.</summary>
        /// <param name="v11"> Value at the corner (0,0). </param>
        /// <param name="v21"> Value at the corner (1,0). </param>
        /// <param name="v12"> Value at the corner (0,1). </param>
        /// <param name="v22"> Value at the corner (1,1). </param>
        /// <param name="tx"> Parameter in x direction. </param>
        /// <param name="ty"> Parameter in y direction. </param>
        public static N Eval<N>(N v11, N v21, N v12, N v22, N tx, N ty)
            where N : INumberBase<N>
        {
            var bottom = Linear.Eval(v11, v21, tx);
            var top = Linear.Eval(v12, v22, tx);

            return Linear.Eval(bottom, top, ty);
        }
    }

    /// <summary>Spherical linear interpolation of an angle.</summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Slerp">Wikipedia</a></remarks>
    public static class Angular
    {
        /// <summary>Angle at a parameter between two angles taking the shorter way around.</summary>
        public static N Eval<N>(N from, N to, N t)
            where N : IFloatingPointIeee754<N>
            => from + (Difference(from, to) * t);

        /// <summary>The shortest signed difference of two angles. It is in range (-pi, pi].</summary>
        public static N Difference<N>(N from, N to)
            where N : IFloatingPointIeee754<N>
        {
            var twoPi = N.Tau;
            var difference = (to - from) % twoPi;

            if (difference > N.Pi)
                difference -= twoPi;
            else if (difference <= -N.Pi)
                difference += twoPi;

            return difference;
        }

        /// <summary>Wrap an angle into range [0, 2*pi).</summary>
        public static N Wrapped<N>(N angle)
            where N : IFloatingPointIeee754<N>
        {
            var rest = angle % N.Tau;
            if (rest < N.Zero)
                rest += N.Tau;

            // a tiny negative remainder rounds to a full turn once the period is added
            return rest >= N.Tau ? N.Zero : rest;
        }

        /// <summary>Rotate an angle towards another one by at most a given step.</summary>
        public static N Towards<N>(N from, N to, N maxStep)
            where N : IFloatingPointIeee754<N>
        {
            var difference = Difference(from, to);

            return N.Abs(difference) <= maxStep
                ? to
                : from + (N.CopySign(maxStep, difference));
        }
    }

    /// <summary>Easing of the interpolation parameter.</summary>
    /// <remarks>
    /// Every function maps range [0,1] onto range [0,1] keeping both ends.
    /// <a href="https://en.wikipedia.org/wiki/Smoothstep">Wikipedia</a>
    /// </remarks>
    public static class Easing
    {
        /// <summary> Clamp a parameter into range [0,1]. </summary>
        public static N Clamped<N>(N t)
            where N : INumber<N>
            => N.Clamp(t, N.Zero, N.One);

        /// <summary> Cubic Hermite easing 3t^2 - 2t^3 with a zero slope at both ends. </summary>
        public static N SmoothStep<N>(N t)
            where N : INumber<N>
        {
            t = Clamped(t);
            return t * t * (N.CreateTruncating(3) - (N.CreateTruncating(2) * t));
        }

        /// <summary> Quintic easing 6t^5 - 15t^4 + 10t^3 with a zero slope and curvature at both ends. </summary>
        public static N SmootherStep<N>(N t)
            where N : INumber<N>
        {
            t = Clamped(t);
            return t * t * t * ((t * ((t * N.CreateTruncating(6)) - N.CreateTruncating(15))) + N.CreateTruncating(10));
        }

        /// <summary> Quadratic easing t^2, slow at the start. </summary>
        public static N QuadraticIn<N>(N t)
            where N : INumber<N>
            => t * t;

        /// <summary> Quadratic easing 1-(1-t)^2, slow at the end. </summary>
        public static N QuadraticOut<N>(N t)
            where N : INumber<N>
        {
            var inverse = N.One - t;
            return N.One - (inverse * inverse);
        }

        /// <summary> Sinusoidal easing, slow at both ends. </summary>
        public static N SineInOut<N>(N t)
            where N : ITrigonometricFunctions<N>
            => (N.One - N.Cos(N.Pi * t)) / N.CreateTruncating(2);

        /// <summary>Frame rate independent exponential approach of a target.</summary>
        /// <remarks>
        /// It is the correct replacement of the naive <c>value += (target-value) * rate</c> smoothing
        /// which depends on the length of a frame.
        /// </remarks>
        /// <param name="rate"> Fraction of the remaining difference closed in one time unit, it is in range (0,1). </param>
        /// <param name="deltaTime"> Elapsed time. </param>
        public static N ExponentialDecay<N>(N rate, N deltaTime)
            where N : IPowerFunctions<N>
            => N.One - N.Pow(N.One - rate, deltaTime);
    }

    /// <summary>Cubic Bezier and Catmull-Rom curves in two dimensions.</summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/B%C3%A9zier_curve">Wikipedia</a></remarks>
    public static class Curve
    {
        /// <summary>Point of a quadratic Bezier curve at a parameter.</summary>
        public static (N X, N Y) QuadraticBezier<N>((N X, N Y) point1, (N X, N Y) controlPoint, (N X, N Y) point2, N t)
            where N : INumberBase<N>
        {
            var inverse = N.One - t;
            var w1 = inverse * inverse;
            var w2 = N.CreateTruncating(2) * inverse * t;
            var w3 = t * t;

            return ((w1 * point1.X) + (w2 * controlPoint.X) + (w3 * point2.X),
                    (w1 * point1.Y) + (w2 * controlPoint.Y) + (w3 * point2.Y));
        }

        /// <summary>Point of a cubic Bezier curve at a parameter.</summary>
        public static (N X, N Y) CubicBezier<N>((N X, N Y) point1, (N X, N Y) controlPoint1,
            (N X, N Y) controlPoint2, (N X, N Y) point2, N t)
            where N : INumberBase<N>
        {
            var inverse = N.One - t;
            var three = N.CreateTruncating(3);
            var w1 = inverse * inverse * inverse;
            var w2 = three * inverse * inverse * t;
            var w3 = three * inverse * t * t;
            var w4 = t * t * t;

            return ((w1 * point1.X) + (w2 * controlPoint1.X) + (w3 * controlPoint2.X) + (w4 * point2.X),
                    (w1 * point1.Y) + (w2 * controlPoint1.Y) + (w3 * controlPoint2.Y) + (w4 * point2.Y));
        }

        /// <summary>
        /// Point of a Catmull-Rom spline segment at a parameter.
        /// The curve passes through the two inner points.
        /// </summary>
        /// <remarks><a href="https://en.wikipedia.org/wiki/Centripetal_Catmull%E2%80%93Rom_spline">Wikipedia</a></remarks>
        public static (N X, N Y) CatmullRom<N>((N X, N Y) point0, (N X, N Y) point1,
            (N X, N Y) point2, (N X, N Y) point3, N t)
            where N : INumberBase<N>
        {
            var two = N.CreateTruncating(2);
            var three = N.CreateTruncating(3);
            var four = N.CreateTruncating(4);
            var five = N.CreateTruncating(5);
            var half = N.One / two;

            var t2 = t * t;
            var t3 = t2 * t;

            var w0 = -t3 + (two * t2) - t;
            var w1 = (three * t3) - (five * t2) + two;
            var w2 = (-three * t3) + (four * t2) + t;
            var w3 = t3 - t2;

            return (half * ((w0 * point0.X) + (w1 * point1.X) + (w2 * point2.X) + (w3 * point3.X)),
                    half * ((w0 * point0.Y) + (w1 * point1.Y) + (w2 * point2.Y) + (w3 * point3.Y)));
        }
    }
}
