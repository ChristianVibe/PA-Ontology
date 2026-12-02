// Spatial grid for efficient neighbor queries.
// A single possible trajectory in P.
// A bundle of rays representing all possible trajectories of a single particle in P.
static class Program {
    // Note: Simulation parameters chosen for clarity, not performance.
    // Total rays simulated = NumberOfParticles × NumberOfRaysPerParticle.
    public static void Main() {
        const int numberOfParticles = 20000;
        const int numberOfRaysPerParticle = 20000;
        const double wavelength = 0.2;
        const double hitbox = 0.2;
        const int bucketSize = 240;
        const double pressureStrength = 0.5;
        const int maxCount = 1000;
        const int seed = 42;

        // resolutionMultiplier and neighborRadius chosen empirically.
        // Higher values increase smoothness of the local compatibility kernel
        // but also increase computational cost.
        const int ResolutionMultiplier = 5;
        const int NeighborRadius = 5;

        var Geometry = new Geometry() {
            CanvasSize = 24,
            BarrierX = 0,
            ReceptorX = 20,
            EmitterX = -10,
            SlitHalfHeight = 0.25,
            SlitGap = 2
        };

        var Emitter = new Emitter(wavelength);
        var Rng = new Random(seed);

        Console.Write("Does the simulation include a which-path-detector? (y/n) ");
        bool hasWhichPathDetector = Console.ReadLine() == "y";
        var buckets = new int[bucketSize];
        var whichPathBuckets = new int[bucketSize];
        var interactions = Enum.GetValues<Intersection>().ToDictionary(i => i, i => 0);
        // start experiment
        // Each particle evolves until all possible trajectories resolve.
        // When the bundle becomes empty, the interaction kernel determines
        // the final detection probabilities, and 𝒜 selects the actual outcome.
        for (int particleCounter = 0; particleCounter < numberOfParticles; ++particleCounter) {
            var Particle = Emitter.Emit(numberOfRaysPerParticle, Geometry, Rng);
            while (Particle.Count > 0) {
                Particle.EvolvePossibilities(pressureStrength, wavelength, Geometry, hitbox, ResolutionMultiplier, NeighborRadius);
                Universe.FindResolutionsOutsideCanvas(Particle, Geometry, maxCount);
                Universe.FindResolutionsAtBarrier(Particle, Geometry, hasWhichPathDetector);
                Universe.FindResolutionsAtReceptor(Particle, Geometry);
                if (Particle.Count == 0) {
                    var probabilities = Universe.InteractionCompatibilityKernel(Particle, Geometry, wavelength, bucketSize);
                    if (probabilities != null) {
                        // Replace the uniform probabilities of all rays detected at the receptor
                        // with the ones computed by the interaction kernel.
                        Particle.CandidateResolutions.RemoveAll(r => r.intersection == Intersection.DetectedAtReceptor);
                        for (int i = 0; i < probabilities.Length; i++) {
                            Particle.CandidateResolutions.Add((probabilities[i], Intersection.DetectedAtReceptor, new(-1, new(Geometry.ReceptorX, (Geometry.CanvasSize * i + 0.5) / bucketSize), new(0, 0))));
                        }
                    }
                    (Intersection interaction, double y) = Universe.Actualize(Particle, Rng);
                    interactions[interaction]++;
                    if (interaction == Intersection.DetectedAtReceptor) {
                        int bucketIndex = (int)(y / Geometry.CanvasSize * bucketSize);
                        bucketIndex = Math.Clamp(bucketIndex, 0, bucketSize - 1);
                        buckets[bucketIndex]++;
                        if (Particle.PassedWpd) {
                            whichPathBuckets[bucketIndex]++;
                        }
                    }
                }
            }
            Console.Error.WriteLine($"Simulated {particleCounter} particles...");
        }
        // end experiment
        foreach (var interaction in interactions) {
            Console.WriteLine($"{interaction.Key}: {interaction.Value}");
        }
        Console.WriteLine("Receptor detection distribution");
        Console.WriteLine("BucketIndex Count WhichPathCount");
        for (int i = 0; i < bucketSize; i++) {
            Console.WriteLine($"{i} {buckets[i]} {whichPathBuckets[i]}");
        }
    }
}