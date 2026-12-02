// Spatial grid for efficient neighbor queries.
// A single possible trajectory in P.
class Ray(int index, Vector position, Vector velocity) {
    public int Index => index;
    public Vector Velocity = velocity;
    public readonly List<Vector> Waypoints = [position];
}
