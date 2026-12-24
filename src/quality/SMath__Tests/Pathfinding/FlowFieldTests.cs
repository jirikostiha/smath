using SMath.Grid2D;
using SMath.Pathfinding;
using Xunit;

namespace SMath;

public class FlowFieldTests
{
    private readonly struct OpenMap : IGridPredicate
    {
        public bool Test(int x, int y)
            => true;
    }

    [Fact]
    public void FromDistances_WithDiagonalConnectivity_KeepsOffTheCornersOfObstacles()
    {
        // walls at (4,3) and (3,4) touch by a corner, the target lies diagonally past it
        const int width = 7;
        const int height = 7;
        var walls = new byte[width * height];
        walls[(3 * width) + 4] = 1;
        walls[(4 * width) + 3] = 1;
        var isPassable = new GridNegatedPredicate<GridMaskPredicate>(new GridMaskPredicate(walls, width, height));

        var distances = new int[width * height];
        new GridPathfinder(width, height).Fill((6, 6), new GridPassabilityCost<GridNegatedPredicate<GridMaskPredicate>>(isPassable),
            distances, GridConnectivity.Diagonal);
        var directions = new byte[width * height];
        FlowField.FromDistances(distances, width, height, directions, GridConnectivity.Diagonal);

        var path = FlowField.Path(directions, width, (3, 3)).ToArray();

        Assert.Equal((6, 6), path[^1]);
        for (var i = 1; i < path.Length; i++)
        {
            var (x, y) = path[i - 1];
            var (nx, ny) = path[i];
            Assert.True(isPassable.Test(nx, y) && isPassable.Test(x, ny), $"step {path[i - 1]} to {path[i]} cuts a corner");
        }
    }

    [Fact]
    public void FromDistances_OfTargetCell_HasNoDirection()
    {
        var distances = new[] { 0, 1, 2, 3 };
        var directions = new byte[distances.Length];

        var count = FlowField.FromDistances(distances, 4, 1, directions);

        Assert.Equal(3, count);
        Assert.Equal(GridDirection.None, directions[0]);
    }

    [Fact]
    public void FromDistances_OfUnreachableCell_HasNoDirection()
    {
        var distances = new[] { 0, 1, int.MaxValue, int.MaxValue };
        var directions = new byte[distances.Length];

        FlowField.FromDistances(distances, 4, 1, directions);

        Assert.Equal(GridDirection.None, directions[2]);
        Assert.Equal(GridDirection.None, directions[3]);
    }

    [Fact]
    public void Next_LeadsDownhill()
    {
        var distances = new[] { 0, 1, 2, 3 };
        var directions = new byte[distances.Length];

        FlowField.FromDistances(distances, 4, 1, directions);

        Assert.Equal((2, 0), FlowField.Next(directions, 4, (3, 0)));
        Assert.Equal((0, 0), FlowField.Next(directions, 4, (0, 0)));
    }

    [Fact]
    public void Path_EndsAtTarget()
    {
        var pathfinder = new GridPathfinder(5, 5);
        var distances = new int[25];
        var directions = new byte[25];

        pathfinder.Fill((0, 0), new GridPassabilityCost<OpenMap>(default), distances);
        FlowField.FromDistances(distances, 5, 5, directions);

        var path = FlowField.Path(directions, 5, (4, 4)).ToArray();

        Assert.Equal((4, 4), path[0]);
        Assert.Equal((0, 0), path[^1]);
        Assert.Equal(9, path.Length);
    }

    [Fact]
    public void Path_OfCycle_Throws()
    {
        // east, then west: the two cells point at each other
        var directions = new byte[] { 0, 4 };

        Assert.Throws<ArgumentException>(() => FlowField.Path(directions, 2, (0, 0)).ToArray());
    }

    [Fact]
    public void Next_OutOfGrid_Throws()
    {
        // the last cell of the first row points east, past the edge into the next row
        var directions = new byte[] { 0, 0, GridDirection.None, GridDirection.None };

        Assert.Throws<ArgumentException>(() => FlowField.Next(directions, 2, (1, 0)));
    }

    [Theory]
    [InlineData(GridConnectivity.Diagonal)]
    [InlineData(GridConnectivity.DiagonalCornerCutting)]
    public void FromDistances_WhereADiagonalStepIsMoreExpensive_FollowsTheCheapestPath(GridConnectivity connectivity)
    {
        // leaving the heavy cell (1,1) costs 5000 by an axial and 7070 by a diagonal step, another axial step costs 1000
        var distances = new int[4];
        new GridPathfinder(2, 2).Fill((0, 0), new GridCostMap([1, 1, 1, 5], 2), distances, connectivity);
        var directions = new byte[4];

        FlowField.FromDistances(distances, 2, 2, directions, connectivity);

        var (x, y) = FlowField.Next(directions, 2, (1, 1));
        Assert.Equal(6000, distances[3]);
        Assert.Equal(1000, distances[(y * 2) + x]);
    }
}
