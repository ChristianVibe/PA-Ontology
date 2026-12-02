// Spatial grid for efficient neighbor queries.
// A single possible trajectory in P.
// A bundle of rays representing all possible trajectories of a single particle in P.
static class Universe {
    // Identify rays that leave the canvas (absorbed by environment)
    // this prevents the simulation from going into an endless loop, if a ray "goes dark"
    internal static void FindResolutionsOutsideCanvas(RayBundle particle, Geometry geometry, int maxCount) {
        foreach (var ray in particle.Values.ToList()) {
            if (!ray.Waypoints.Last().Inside(-geometry.CanvasSize, geometry.CanvasSize, 0, geometry.CanvasSize) || ray.Waypoints.Count > maxCount) {
                particle.Remove(ray.Index);
                particle.CandidateResolutions.Add((1, Intersection.OutsideCanvas, ray));
            }
        }
    }

    // Identify rays that cross the barrier plane
    // If they don't go through a slit → absorbed at barrier.
    internal static void FindResolutionsAtBarrier(RayBundle particle, Geometry geometry, bool hasWhichPathDetector) {
        foreach (var ray in particle.Values.ToList()) {
            if (ray.Waypoints[^2].X <= geometry.BarrierX && ray.Waypoints.Last().X >= geometry.BarrierX) {
                bool inTopSlit = ray.Waypoints.Last().Y >= geometry.Slit1Top && ray.Waypoints.Last().Y <= geometry.Slit1Bottom;
                bool inBottomSlit = ray.Waypoints.Last().Y >= geometry.Slit2Top && ray.Waypoints.Last().Y <= geometry.Slit2Bottom;
                if (!inTopSlit && !inBottomSlit) {
                    particle.Remove(ray.Index);
                    particle.CandidateResolutions.Add((1, Intersection.AbsorbedAtBarrier, ray));
                } else if (hasWhichPathDetector && inTopSlit) {
                    particle.Remove(ray.Index);
                    particle.CandidateResolutions.Add((1, Intersection.DetectedAtWhichPath, ray));
                }
            }
        }
    }

    // Identify rays that cross the receptor plane within the hitbox → detected at receptor.
    internal static void FindResolutionsAtReceptor(RayBundle particle, Geometry geometry) {
        foreach (var ray in particle.Values.ToList()) {
            if (ray.Waypoints.Last().X >= geometry.ReceptorX) {
                particle.Remove(ray.Index);
                particle.CandidateResolutions.Add((1, Intersection.DetectedAtReceptor, ray));
            }
        }
    }

    // Compute the compatibility of all rays detected at the receptor
    // This is the only place where interference happens:
    // rays that arrive at the same Y‑position on the receptor, but come from different paths,
    // can interfere constructively or destructively.
    public static double[] InteractionCompatibilityKernel(RayBundle particle, Geometry geometry, double wavelength, int bucketSize) {
        // Rays that actually hit the receptor
        var receptorResolutions = particle.CandidateResolutions.Where(r => r.intersection == Intersection.DetectedAtReceptor).ToList();
        var receptorBuckets = new double[bucketSize];
        double bucketHeight = (double)geometry.CanvasSize / bucketSize;

        for (int i = 0; i < bucketSize; i++) {
            double yMin = i * bucketHeight;
            double yMax = (i + 1) * bucketHeight;
            var bucketRays = receptorResolutions.Select(r => r.ray).Select(ray => {
                var p1 = ray.Waypoints[^2];
                var p2 = ray.Waypoints[^1];

                // Linear interpolation to find the exact Y-coordinate where the ray
                // crosses the receptor plane. Required because waypoints do not
                // necessarily land exactly on the receptor X position.
                double t = (geometry.ReceptorX - p1.X) / (p2.X - p1.X);
                double yHit = p1.Y + t * (p2.Y - p1.Y);
                return (ray, hit: new Vector(geometry.ReceptorX, yHit));
            }).Where(br => br.hit.Y >= yMin && br.hit.Y < yMax).ToList();


            if (bucketRays.Count != 0) {
                var misalignment =
                    bucketRays.Select(br => Vector.Misalignment(br.ray.Waypoints[^2], br.hit, wavelength))
                    .Aggregate(new Vector(0.0, 0.0), (total, m) => total + m);
                receptorBuckets[i] = misalignment.LengthSquared / bucketRays.Count;
            }
        }
        // Normalize bucket strengths so that the total probability equals
        // the number of rays detected at the receptor.
        // This converts coherence magnitudes into ac½tual detection weights.
        return receptorBuckets.Select(p => p / receptorBuckets.Sum() * receptorResolutions.Count).ToArray();
    }

    // Actualization operator 𝒜:
    // Stochastically selects one resolution weighted by compatibility.
    // If a which-path detection occurs, the particle's RayBundle is pruned to the
    // subset of rays consistent with that detection.
    public static (Intersection interaction, double y) Actualize(RayBundle particle, Random rng) {
        var resolutions = particle.CandidateResolutions.ToList();
        var (_, intersection, ray) = resolutions.StochasticChoice(r => r.weight, rng);
        if (intersection == Intersection.DetectedAtWhichPath) {
            // If a which-path detection occurs, the particle starts progressing from that point onward,
            // with all possibilities compatible with that detection.
            particle.Clear();
            particle.CandidateResolutions.Clear();
            particle.PassedWpd = true;
            foreach (var r in resolutions.Where(d => d.intersection == Intersection.DetectedAtWhichPath)) {
                particle.Add(r.ray.Index, new(r.ray.Index, r.ray.Waypoints.Last(), r.ray.Velocity));
            }
        }
        return (intersection, ray.Waypoints.Last().Y);
    }
}
