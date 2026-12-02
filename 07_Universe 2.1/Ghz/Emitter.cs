namespace GhZRotation;

public class Emitter(Universe universe, Random rnd) {
    // the code uses a performance hack: the ontology dictates that each Particle should have a RayBundle[numberOfRays]
    // of admissible futures. Since Apparatus.Measure() only selects one randomly, we simply add only one Ray to the
    // Particles RayBundle. As a consequence PruneEntangledBundles replaces the Ray of the entangled partners instead of 
    // pruning all incompatible Rays.
    public (Particle alice, Particle bob, Particle charlie) Emit() {
        var triplet = (a: new Particle(), b: new Particle(), c: new Particle());
        foreach (var p in new[] { triplet.a, triplet.b, triplet.c }) {
            var orientation = rnd.RandomUnitVector();
            p.Add(new(orientation.X, orientation.Y, orientation.Z));
        }
        var entanglement = new Entanglement();
        entanglement.Particles.AddRange([triplet.a, triplet.b, triplet.c]);
        universe.Entanglements[triplet.a] = entanglement;
        universe.Entanglements[triplet.b] = entanglement;
        universe.Entanglements[triplet.c] = entanglement;
        return triplet;
    }
}
