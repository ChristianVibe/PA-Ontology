// Spatial grid for efficient neighbor queries.
class SpatialGrid {
    private readonly double Scale;
    private readonly int NeighborRadius;
    private readonly int MinCellX;
    private readonly int MaxCellX;
    private readonly int MinCellY;
    private readonly int MaxCellY;
    private readonly int GridSizeX;
    private readonly int GridSizeY;
    private readonly (Vector center, double strength)?[,] centers;

    public SpatialGrid(IEnumerable<Ray> rays, double minCoordX, double maxCoordX, double minCoordY, double maxCoordY, double cellSize, double resolutionMultiplier, int neighborRadius) {
        Scale = resolutionMultiplier / cellSize;
        NeighborRadius = neighborRadius;
        MinCellX = (int)Math.Floor(minCoordX * Scale);
        MaxCellX = (int)Math.Floor(maxCoordX * Scale);
        MinCellY = (int)Math.Floor(minCoordY * Scale);
        MaxCellY = (int)Math.Floor(maxCoordY * Scale);
        GridSizeX = MaxCellX - MinCellX + 1;
        GridSizeY = MaxCellY - MinCellY + 1;
        var grid = new List<Ray>[GridSizeX, GridSizeY];
        centers = new (Vector center, double strength)?[GridSizeX, GridSizeY];
        foreach (var ray in rays) {
            var p = ray.Waypoints.Last();
            var (ix, iy) = ToIndex(p);
            grid[ix, iy] ??= [];
            grid[ix, iy].Add(ray);
        }

        for (int x = 0; x < GridSizeX; x++) {
            for (int y = 0; y < GridSizeY; y++) {
                var list = grid[x, y];
                if (list == null || list.Count == 0) continue;
                var sum = list.Aggregate(new Vector(0, 0), (acc, ray) => acc + ray.Waypoints.Last());
                centers[x, y] = (sum / list.Count, list.Count);
            }
        }
    }

    private (int ix, int iy) ToIndex(Vector p) {
        int cx = (int)Math.Floor(p.X * Scale);
        int cy = (int)Math.Floor(p.Y * Scale);
        int ix = cx - MinCellX;
        int iy = cy - MinCellY;
        return (ix, iy);
    }

    public IEnumerable<(Vector center, double strength, bool isCenter)> QueryNeighbors(Ray ray) {
        var p = ray.Waypoints.Last();
        var (cx, cy) = ToIndex(p);

        for (int dx = -NeighborRadius; dx <= NeighborRadius; dx++) {
            for (int dy = -NeighborRadius; dy <= NeighborRadius; dy++) {
                int x = cx + dx;
                int y = cy + dy;

                if (x < 0 || x >= GridSizeX || y < 0 || y >= GridSizeY)
                    continue;

                var c = centers[x, y];
                if (c.HasValue)
                    yield return (c.Value.center, c.Value.strength, dx == 0 && dy == 0);
            }
        }
    }
}
