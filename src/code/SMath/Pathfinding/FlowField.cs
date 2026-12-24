using SMath.Grid2D;

namespace SMath.Pathfinding;

/// <summary>Field of directions leading every cell of a two dimensional grid towards the closest target.</summary>
/// <remarks>
/// It is the tool of choice when many agents head to the same few targets.
/// One build costs a single Dijkstra search over the grid,
/// afterwards every agent gets its step in constant time.
/// <a href="https://en.wikipedia.org/wiki/Vector_field">Wikipedia</a>
/// </remarks>
public static class FlowField
{
    /// <summary>Build a field of directions from a field of costs.</summary>
    /// <param name="distances"> Row-major costs, see <see cref="GridPathfinder.Fill{TCost}(ReadOnlySpan{ValueTuple{int, int}}, TCost, Span{int}, GridConnectivity, int)"/>. </param>
    /// <param name="width"> Count of cells in x direction. </param>
    /// <param name="height"> Count of cells in y direction. </param>
    /// <param name="directions">
    /// Row-major buffer of the resulting direction indexes, see <see cref="GridDirection"/>.
    /// Targets and unreachable cells get <see cref="GridDirection.None"/>.
    /// With <see cref="GridConnectivity.Diagonal"/> an unreached axial neighbor blocks the diagonal steps past it,
    /// so after a fill limited by a maximal cost a cell next to the limit may get no direction.
    /// </param>
    /// <param name="connectivity"> Allowed steps. </param>
    /// <returns> Count of cells with a direction. </returns>
    public static int FromDistances(ReadOnlySpan<int> distances, int width, int height, Span<byte> directions,
        GridConnectivity connectivity = GridConnectivity.Axial)
    {
        var directionIncrement = GridNeighborhood.DirectionIncrement(connectivity);
        var keepOffCorners = connectivity == GridConnectivity.Diagonal;
        var deltas = GridDirection.All;
        var count = 0;

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var index = (y * width) + x;
                var distance = distances[index];

                directions[index] = GridDirection.None;
                if (distance == int.MaxValue || distance == 0)
                    continue;

                var bestDistance = distance;
                var bestStepCost = GridStep.StraightCost;
                for (var direction = 0; direction < GridDirection.Count; direction += directionIncrement)
                {
                    var delta = deltas[direction];
                    var nx = x + delta.X;
                    var ny = y + delta.Y;

                    if (!Grid.Contains(nx, ny, width, height))
                        continue;

                    // an unreached axial neighbor of a reached cell is impassable or over the cost limit,
                    // a diagonal step past it slips through the corner the search refused
                    if (keepOffCorners && !GridDirection.IsAxial(direction)
                        && (distances[(y * width) + nx] == int.MaxValue || distances[(ny * width) + x] == int.MaxValue))
                    {
                        continue;
                    }

                    var neighborDistance = distances[(ny * width) + nx];
                    var stepCost = GridDirection.IsAxial(direction) ? GridStep.StraightCost : GridStep.DiagonalCost;

                    // the cheapest path takes the steepest descent, the drop related to the cost of the step;
                    // the lowest neighbor alone would prefer a diagonal step even where it leads to a more expensive path
                    var steepness = (long)(distance - neighborDistance) * bestStepCost;
                    var bestSteepness = (long)(distance - bestDistance) * stepCost;
                    if (steepness > bestSteepness || (steepness == bestSteepness && neighborDistance < bestDistance))
                    {
                        bestDistance = neighborDistance;
                        bestStepCost = stepCost;
                        directions[index] = (byte)direction;
                    }
                }

                if (directions[index] != GridDirection.None)
                    count++;
            }
        }

        return count;
    }

    /// <summary>Cell the field leads to from a cell.</summary>
    /// <returns> The next cell or the very same cell if it is a target or unreachable. </returns>
    /// <exception cref="ArgumentException"> The direction of the cell leads out of the grid. </exception>
    public static (int X, int Y) Next(ReadOnlySpan<byte> directions, int width, (int X, int Y) cell)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), width, "Width must be positive.");

        var direction = directions[(cell.Y * width) + cell.X];
        if (direction == GridDirection.None)
            return cell;

        // a step past the edge would otherwise land in another row and read a wrong direction there
        var next = GridDirection.Step(cell, direction);
        if (!Grid.Contains(next, width, directions.Length / width))
            throw new ArgumentException("The direction leads out of the grid.", nameof(directions));

        return next;
    }

    /// <summary>
    /// Cells the field leads through from a cell towards a target.
    /// The start cell is included, the target cell is the last one.
    /// </summary>
    /// <remarks>
    /// A field from <see cref="FromDistances"/> of the same width descends the distances at every step, so the path
    /// visits a cell at most once and ends. Any other content could lead in a cycle or out of the grid; the path stops
    /// there with an exception instead of running forever or reading another row.
    /// </remarks>
    /// <exception cref="ArgumentException"> While enumerating, the directions lead in a cycle or out of the grid. </exception>
    public static IEnumerable<(int X, int Y)> Path(byte[] directions, int width, (int X, int Y) from)
    {
        ArgumentNullException.ThrowIfNull(directions);

        var cell = from;

        for (var visited = 1; ; visited++)
        {
            yield return cell;

            var next = Next(directions, width, cell);
            if (next == cell)
                yield break;

            if (visited == directions.Length)
                throw new ArgumentException("The directions lead in a cycle.", nameof(directions));

            cell = next;
        }
    }
}
