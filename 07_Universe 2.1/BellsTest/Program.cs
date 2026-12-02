
public static class Program {
    const int Trials = 10000;
    const int NumberOfParticleRays = 100;
    const int NumberOfApparatusRays = 10000;
    const double Hitbox = 0.1;
    const int seed = 42;

    public static void Main() {
        var rnd = new Random(seed);

        var x = new Vector(1, 0, 0);
        var z = new Vector(0, 0, 1);

        var a0 = z;
        var a1 = x;
        var b0 = (1.0 / Math.Sqrt(2.0)) * (x + z);
        var b1 = (1.0 / Math.Sqrt(2.0)) * ((-1.0) * x + z);

        double E00 = 0, E01 = 0, E10 = 0, E11 = 0;
        int N00 = 0, N01 = 0, N10 = 0, N11 = 0;

        var nullTrials = 0;

        for (int k = 0; k < Trials; k++) {
            var universe = new Universe(rnd) {
                CanEntitiesInteract = Matches,
                CanRaysInteract = Matches
            };
            universe.OnActualize += OnActualize;

            var emitter = new Emitter(0, 1, rnd);
            Console.WriteLine();
            Console.WriteLine($"Trial {k + 1}/{Trials}");
            Console.WriteLine();
            var choice = rnd.Next(4);
            (Vector a, Vector b) = choice switch {
                0 => (a0, b0),
                1 => (a0, b1),
                2 => (a1, b0),
                3 => (a1, b1),
                _ => throw new()
            };
            var alicesposition = rnd.Next(1, 3);
            var bobsposition = 3 - alicesposition;
            var alicesApparatus = new Apparatus(alicesposition, NumberOfApparatusRays, a, Scientist.Alice, Hitbox, rnd);
            var bobsApparatus = new Apparatus(bobsposition, NumberOfApparatusRays, b, Scientist.Bob, Hitbox, rnd);
            var entangledPair = emitter.Emit(NumberOfParticleRays);
            universe.AddEntity(alicesApparatus);
            universe.AddEntity(bobsApparatus);
            universe.AddEntanglement(entangledPair);
            for (int i = 0; i < 10; i++) {
                universe.Evolve();
            }
            var alicesResult = alicesApparatus.Measurement;
            var bobsResult = bobsApparatus.Measurement;
            if (alicesResult != null && bobsResult != null) {
                var ab = alicesResult.Value * bobsResult.Value;
                switch (choice) {
                    case 0: E00 += ab; N00++; break;
                    case 1: E01 += ab; N01++; break;
                    case 2: E10 += ab; N10++; break;
                    case 3: E11 += ab; N11++; break;
                    default: throw new();
                }
            } else {
                nullTrials++; N00++; N01++; N10++; N11++;
            }
            PrintReport(E00, E01, E10, E11, N00, N01, N10, N11, nullTrials);
        }
    }

    private static void PrintReport(double E00, double E01, double E10, double E11, int N00, int N01, int N10, int N11, int nullTrials) {
        var e00 = E00 / Math.Max(1, N00);
        var e01 = E01 / Math.Max(1, N01);
        var e10 = E10 / Math.Max(1, N10);
        var e11 = E11 / Math.Max(1, N11);
        var S = Math.Abs(e00 + e01 + e10 - e11);

        Console.WriteLine($"Trials with null result: {nullTrials}");
        Console.WriteLine($"  E(a0,b0) = {e00:F4}");
        Console.WriteLine($"  E(a0,b1) = {e01:F4}");
        Console.WriteLine($"  E(a1,b0) = {e10:F4}");
        Console.WriteLine($"  E(a1,b1) = {e11:F4}");
        Console.WriteLine($"S = {S:F4}  (target ≈ 2.828)");
    }

    private static void OnActualize(Universe universe, Entity entity1, Ray ray1, Entity entity2, Ray ray2, Entanglement? entanglement1, Entanglement? entanglement2) {
        if (entity1 is Particle particle && ray1 is ParticleRay particleRay && entity2 is Apparatus apparatus && ray2 is ApparatusRay apparatusRay) {
            if (apparatus.Measurement != null) throw new Exception();
            apparatus.Measure(apparatusRay);
            // update the entanglement to reflect the measurement result. The actualization consumes an amount of spin equal to the measurement value,
            // so we update the total spin of the entanglement to reflect that.
            ((BellsTestEntanglement)entanglement1!).RegisterSpin(apparatus.Measurement!.Value * apparatus.Setting);
            // simulating that the particle is absorbed by the apparatus and no longer is relevant to the universe, so we remove it from the universe
            universe.RemoveEntity(particle);
        }
    }

    private static bool Matches(Entity a, Entity b) =>
        a is Particle particle && 
        b is Apparatus apparatus && particle.Owner == apparatus.Owner;

    private static bool Matches(Entity entity1, Ray ray1, Entity entity2, Ray ray2) => 
        ray1 is ParticleRay particleRay &&
        ray2 is ApparatusRay apparatusRay &&
        apparatusRay.IsCompatible(particleRay);
}