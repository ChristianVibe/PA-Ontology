namespace GhZRotation;

public class Universe(Random rnd) {
    public Dictionary<Particle, Entanglement> Entanglements = [];

    public int? ActualizeAndAlign(Apparatus apparatus, Particle particle, double hitbox) {
        var result = apparatus.Measure(particle, hitbox, rnd);
        if (result == null) {
            return null;
        } else {
            // this implements the assumption that the apparatus actually realigns the particle upon measurement
            var orientation = apparatus.Setting * result.Value;
            particle.Clear();
            particle.Add(new(orientation.X, orientation.Y, orientation.Z));
            PruneEntangledBundles(particle);
            return result;
        }
    }

    public void PruneEntangledBundles(Particle cause) {
        var effect = Entanglements[cause];
        effect.Particles.Remove(cause);
        Entanglements.Remove(cause);

        // project the remaining GHZ-type state onto <found|, found = direction the particle was found along
        var causeOrientation = cause[0];
        double theta = Math.Acos(Math.Clamp(causeOrientation.Z, -1f, 1f));
        double phi = Math.Atan2(causeOrientation.Y, causeOrientation.X);
        effect.A *= Math.Cos(theta / 2);
        effect.B *= Complex.FromPolarCoordinates(Math.Sin(theta / 2), -phi);

        if (effect.Particles.Count == 2) {
            // remaining state A|00> + B|11>: each particle is up or down along z.
            // Its ray is +z with probability |A|^2/(|A|^2+|B|^2), otherwise -z.
            double a2 = effect.A.Magnitude * effect.A.Magnitude;
            double b2 = effect.B.Magnitude * effect.B.Magnitude;
            foreach (var p in effect.Particles) {
                p.Clear();
                p.Add(new(0, 0, rnd.NextDouble() < a2 / (a2 + b2) ? 1 : -1));
            }
        } else if (effect.Particles.Count == 1) {
            // pure state A|0> + B|1>: the ray points along its Bloch vector
            double theta2 = 2 * Math.Atan2(effect.B.Magnitude, effect.A.Magnitude);
            double phi2 = effect.B.Phase - effect.A.Phase;
            var p = effect.Particles[0];
            p.Clear();
            p.Add(new(Math.Sin(theta2) * Math.Cos(phi2), Math.Sin(theta2) * Math.Sin(phi2), Math.Cos(theta2)));
        }
    }
}
