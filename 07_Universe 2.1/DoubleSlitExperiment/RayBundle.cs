// Spatial grid for efficient neighbor queries.
// A single possible trajectory in P.
// A bundle of rays representing all possible trajectories of a single particle in P.
class RayBundle : Dictionary<int, Ray> {
    public List<(double weight, Intersection intersection, Ray ray)> CandidateResolutions = [];
    public bool PassedWpd = false;

    // Local P‑evolution: rays steer each other through a purely local compatibility kernel.
    internal void EvolvePossibilities(double pressureStrength, double wavelength, Geometry geometry, double hitbox, double resolutionMultiplier, int neighborRadius) {
        var grid = new SpatialGrid(Values, -geometry.CanvasSize, geometry.CanvasSize, 0, geometry.CanvasSize, wavelength, resolutionMultiplier, neighborRadius);
        Parallel.ForEach(this.Values, ray => {
            ray.Velocity += ComputeGeodesic(ray, this, grid, pressureStrength, wavelength, hitbox);
            ray.Waypoints.Add(ray.Waypoints.Last() + ray.Velocity);
        });
    }

    // Local geometric steering kernel.
    // Rays within the hitbox exert symmetric pressure on each other.
    // This is the sole mechanism producing diffraction in the model.
    // No global phase information is used here.
    internal static Vector ComputeGeodesic(Ray ray, RayBundle particle, SpatialGrid grid, double pressureStrength, double wavelength, double hitbox) {
        Vector steer = new(0, 0);
        var p = ray.Waypoints.Last();
        foreach (var other in grid.QueryNeighbors(ray)) {
            double distance = Vector.Distance(other.center, p);
            var strength = other.strength - (other.isCenter ? 1 : 0);
            if (distance < hitbox && distance > 1e-9) {
                double g = -hitbox + distance;
                Vector d = other.center - p;
                steer += d / distance * g * pressureStrength * strength;
            }
        }

        // Normalize velocity magnitude to the wavelength.
        // Ensures all rays advance in equal spatial steps,
        // which is required for the local-phase model.
        var nv = ray.Velocity + steer / particle.Count;
        double scale = wavelength / nv.Length;
        return nv * scale - ray.Velocity;
    }
}
