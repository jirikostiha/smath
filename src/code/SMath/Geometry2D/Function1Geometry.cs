using System.Numerics;

namespace SMath.Geometry2D;

public static class Function1Geometry
{
    public static class TangentLine
    {
        public static (N A, N B, N C) FromX<N>(N x, N valueInX, N slopeInX)
            where N : INumberBase<N>
            => (-slopeInX, N.One, slopeInX * x - valueInX);

        public static class Slope
        {
            public static N FromX<N>(N derivativeInX)
                where N : INumberBase<N>
                => derivativeInX;
        }
    }

    public static class NormalLine
    {
        public static (N A, N B, N C) FromX<N>(N x, N valueInX, N slopeInX)
            where N : INumberBase<N>
            => N.IsFinite(slopeInX)
                ? (-slopeInX, N.One, slopeInX * x - valueInX)
                : (N.One, N.Zero, -x);

        public static class Slope
        {
            public static N FromX<N>(N derivativeInX)
                where N : INumberBase<N>
                => -N.One / derivativeInX;
        }
    }

    public static class Points
    {
        public static IEnumerable<(N X, N Y)> FromCount<N, NInt>(Func<N, N> function, N from, N to, NInt count)
            where N : INumberBase<N>, IComparisonOperators<N, N, bool>
            where NInt : IBinaryInteger<NInt>
        {
            if (count <= NInt.Zero)
                yield break;

            var step = (to - from) / N.CreateChecked(count);
            if (!(step > N.Zero))
                yield break;

            // indexed, a repeatedly added step drifts and may leave one more point below 'to'
            for (var i = NInt.Zero; i < count; i++)
            {
                var x = from + (N.CreateChecked(i) * step);
                yield return (x, function(x));
            }
        }

        public static IEnumerable<(N X, N Y)> FromStep<N>(Func<N, N> function, N from, N to, N xstep)
            where N : INumberBase<N>, IComparisonOperators<N, N, bool>
        {
            // a non positive (or undefined) step never reaches 'to' and would loop forever
            if (!(xstep > N.Zero))
                yield break;

            // an accumulated step would gather its rounding error and may yield a point too many
            var x = from;
            for (long i = 1; x < to; i++)
            {
                yield return (x, function(x));
                x = from + (N.CreateTruncating(i) * xstep);
            }
        }
    }
}
