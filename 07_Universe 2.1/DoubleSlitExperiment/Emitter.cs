// Spatial grid for efficient neighbor queries.
// A single possible trajectory in P.
// A bundle of rays representing all possible trajectories of a single particle in P.
class Emitter(double wavelength) {
    // Emit a bundle of possible trajectories with small vertical spread.
    public RayBundle Emit(int numberOfRays, Geometry geometry, Random rng) {
        var particle = new RayBundle();
        for (int i = 0; i < numberOfRays; i++) {
            var position = new Vector(geometry.EmitterX, rng.NextDouble(geometry.Slit1Bottom - geometry.SlitGap, geometry.Slit2Top + geometry.SlitGap));
            var velocity = new Vector(wavelength, 0);
            particle.Add(i, new Ray(i, position, velocity));
        }
        return particle;
    }
}
