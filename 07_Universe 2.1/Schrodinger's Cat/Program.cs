public static class Program {
    private const int TotalDetailedRuns = 10000;
    private const int TotalBackwallSweepRuns = 1000;
    private const int Seed = 42;

    // geometry
    // Backwall ... Atom ... Geigercounter ... Cat ... Lid ... Scientist

    public static void Main() {
        var rnd = new Random(Seed);
        DetailedRun(rnd, TotalDetailedRuns);
        BackWallSweep(rnd, TotalBackwallSweepRuns);
    }

    private static bool CanInteract(Entity a, Entity b) => (a, b) switch {
        (AlphaParticle, GeigerCounter) => true,
        (AlphaParticle, BoxWall) => true,
        (Hammer, Vial) => true,
        (Poison, Cat) => true,
        (Poison, BoxWall) => true,
        (Poison, Scientist) => true,
        (CatPhoton, Scientist) => true,
        (CatPhoton, BoxWall) => true,
        (BoxWall, BoxWall) => true,
        _ => false
    };

    private static bool CanInteract(Entity a, Ray ra, Entity b, Ray rb) => (ra, rb) switch {
        (Ray<AlphaParticle.Future> { Future: AlphaParticle.Future.LooseMomentum }, Ray<GeigerCounter.Future> { Future: GeigerCounter.Future.Click }) => true,
        (Ray<AlphaParticle.Future> { Future: AlphaParticle.Future.LooseMomentum }, Ray<BoxWall.Future> { Future: BoxWall.Future.Absorb }) => true,
        (Ray<Hammer.Future> { Future: Hammer.Future.Hit }, Ray<Vial.Future> { Future: Vial.Future.Break }) => true,
        (Ray<Poison.Future> { Future: Poison.Future.Kill }, Ray<Cat.Future> { Future: Cat.Future.Die }) => true,
        (Ray<Poison.Future> { Future: Poison.Future.Kill }, Ray<BoxWall.Future> { Future: BoxWall.Future.Absorb }) => true,
        (Ray<Poison.Future> { Future: Poison.Future.Kill }, Ray<Scientist.Future> { Future: Scientist.Future.Die }) => true,
        (Ray<CatPhoton.Future> { Future: CatPhoton.Future.Absorb }, Ray<BoxWall.Future> { Future: BoxWall.Future.Absorb }) => true,
        (Ray<CatPhoton.Future> { Future: CatPhoton.Future.Absorb }, Ray<Scientist.Future> { Future: Scientist.Future.ObserveAliveCat }) when a is CatPhoton { CatIsDead: false } => true,
        (Ray<CatPhoton.Future> { Future: CatPhoton.Future.Absorb }, Ray<Scientist.Future> { Future: Scientist.Future.ObserveDeadCat }) when a is CatPhoton { CatIsDead: true } => true,
        (Ray<BoxWall.Future> { Future: BoxWall.Future.Absorb }, Ray<BoxWall.Future> { Future: BoxWall.Future.Absorb }) => true,
        _ => false
    };

    private static void OnNextIteration(Universe universe, Random rnd) {
        foreach (var atom in universe.Get<Atom>()) {
            if (rnd.Next(20) == 0) {
                universe.AddEntity(new AlphaParticle(atom.Spacetime, 1));
            }
        }
        foreach (var cat in universe.Get<Cat>()) {
            universe.AddEntity(new CatPhoton(cat.IsDead, cat.Spacetime, 1));
        }
    }

    private static void OnActualize(Universe universe, Entity entity, Ray ray, Entity other, Ray otherRay, Entanglement? entityEntanglement, Entanglement? otherEntanglement) {
        switch (entity) {
            case AlphaParticle alphaParticle when other is GeigerCounter geigerCounter && ray is Ray<AlphaParticle.Future> alphaParticleRay && alphaParticleRay.Future == AlphaParticle.Future.LooseMomentum && otherRay is Ray<GeigerCounter.Future> geigerCounterRay && geigerCounterRay.Future == GeigerCounter.Future.Click:
                alphaParticle.HasLostMomentum = true;
                universe.AddEntity(new Hammer(geigerCounter.Spacetime, 1));
                break;
            case AlphaParticle alphaParticle2 when other is BoxWall boxWall && ray is Ray<AlphaParticle.Future> alphaParticleRay2 && alphaParticleRay2.Future == AlphaParticle.Future.LooseMomentum && otherRay is Ray<BoxWall.Future> boxWallRay && boxWallRay.Future == BoxWall.Future.Absorb:
                alphaParticle2.HasLostMomentum = true;
                break;
            case Hammer hammer when other is Vial vial && ray is Ray<Hammer.Future> hammerRay && hammerRay.Future == Hammer.Future.Hit && otherRay is Ray<Vial.Future> vialRay && vialRay.Future == Vial.Future.Break:
                vial.IsBroken = true;
                universe.RemoveEntity(hammer);
                universe.AddEntity(new Poison(vial.Spacetime, 0.5));
                break;
            case Poison poison when other is Cat cat && ray is Ray<Poison.Future> poisonRay && poisonRay.Future == Poison.Future.Kill && otherRay is Ray<Cat.Future> catRay && catRay.Future == Cat.Future.Die:
                cat.IsDead = true;
                break;
            case Poison poison when other is Scientist scientist && ray is Ray<Poison.Future> poisonRay && poisonRay.Future == Poison.Future.Kill && otherRay is Ray<Scientist.Future> scientistRay && scientistRay.Future == Scientist.Future.Die:
                scientist.IsDead = true;
                break;
            case Poison poison when other is BoxWall boxWall && ray is Ray<Poison.Future> poisonRay && poisonRay.Future == Poison.Future.Kill && otherRay is Ray<BoxWall.Future> boxWallRay && boxWallRay.Future == BoxWall.Future.Absorb:
                universe.RemoveEntity(poison);
                break;
            case CatPhoton catPhoton when other is BoxWall boxWall && ray is Ray<CatPhoton.Future> catPhotonRay && catPhotonRay.Future == CatPhoton.Future.Absorb && otherRay is Ray<BoxWall.Future> boxWallRay && boxWallRay.Future == BoxWall.Future.Absorb:
                universe.RemoveEntity(catPhoton);
                break;
            case CatPhoton catPhoton when other is Scientist scientist && ray is Ray<CatPhoton.Future> catPhotonRay && catPhotonRay.Future == CatPhoton.Future.Absorb && otherRay is Ray<Scientist.Future> scientistRay && scientistRay.Future == Scientist.Future.ObserveAliveCat:
                scientist.ObservedAliveCat = true;
                universe.RemoveEntity(catPhoton);
                break;
            case CatPhoton catPhoton when other is Scientist scientist && ray is Ray<CatPhoton.Future> catPhotonRay && catPhotonRay.Future == CatPhoton.Future.Absorb && otherRay is Ray<Scientist.Future> scientistRay && scientistRay.Future == Scientist.Future.ObserveDeadCat:
                scientist.ObservedDeadCat = true;
                universe.RemoveEntity(catPhoton);
                break;
            case BoxWall boxwall when other is BoxWall boxwall2 && ray is Ray<BoxWall.Future> boxwallRay && boxwallRay.Future == BoxWall.Future.Absorb && otherRay is Ray<BoxWall.Future> boxwallRay2 && boxwallRay2.Future == BoxWall.Future.Absorb:
                break;
        }
    }

    private static void DetailedRun(Random rnd, int TotalRuns) {
        int catAliveSeenAlive = 0;
        int catDeadSeenDead = 0;
        int catDiedWhileWatched = 0;
        int catDiedAfterLastPhoton = 0;
        int scientistDied = 0;
        int neverObserved = 0;

        // Hard ontological invariants (must stay 0)
        int immutabilityViolations = 0; // Saw dead cat when cat is alive
        int boxLeaksBeforeOpen = 0;     // Observed cat while box wall was still closed

        for (int run = 0; run < TotalRuns; run++) {
            var backwall = new BoxWall(-5, 0);
            var atom = new Atom(0);
            var geigercounter = new GeigerCounter(5, 0);
            var vial = new Vial(10, 0);
            var cat = new Cat(15, 0);
            var lid = new BoxWall(20, 0);
            var scientist = new Scientist(25, 0);
            var universe = new Universe(rnd);
            universe.AddEntity(backwall);
            universe.AddEntity(atom);
            universe.AddEntity(geigercounter);
            universe.AddEntity(vial);
            universe.AddEntity(cat);
            universe.AddEntity(lid);
            universe.AddEntity(scientist);
            universe.CanRaysInteract = CanInteract;
            universe.CanRaysInteract = CanInteract;
            universe.OnNextIteration += OnNextIteration;
            universe.OnActualize += OnActualize;
            for (int i = 0; i < 50; i++) {
                if (i < 30 && (scientist.ObservedAliveCat || scientist.ObservedDeadCat)) {
                    boxLeaksBeforeOpen++;
                    break;
                }
                if (i == 30) {
                    universe.RemoveEntity(lid);
                }
                universe.Evolve();
            }
            if (scientist.ObservedDeadCat && !cat.IsDead) immutabilityViolations++;
            if (scientist.IsDead) scientistDied++;
            if (scientist.ObservedAliveCat && scientist.ObservedDeadCat) {
                catDiedWhileWatched++;
            } else if (scientist.ObservedDeadCat) {
                catDeadSeenDead++;
            } else if (scientist.ObservedAliveCat && cat.IsDead) {
                catDiedAfterLastPhoton++;
            } else if (scientist.ObservedAliveCat) {
                catAliveSeenAlive++;
            } else {
                neverObserved++;
            }
        }

        Console.WriteLine($"=== Schrödinger's Cat Witness ({TotalRuns:N0} runs) ===");
        Console.WriteLine($"  Cat alive, observed alive:       {100.0 * catAliveSeenAlive / TotalRuns,6:F2}% ({catAliveSeenAlive})");
        Console.WriteLine($"  Cat dead before box opened:      {100.0 * catDeadSeenDead / TotalRuns,6:F2}% ({catDeadSeenDead})");
        Console.WriteLine($"  Cat died while being watched:    {100.0 * catDiedWhileWatched / TotalRuns,6:F2}% ({catDiedWhileWatched})");
        Console.WriteLine($"  Cat died in-flight (last 10t):   {100.0 * catDiedAfterLastPhoton / TotalRuns,6:F2}% ({catDiedAfterLastPhoton})");
        Console.WriteLine($"  Never observed (poisoned early): {100.0 * neverObserved / TotalRuns,6:F2}% ({neverObserved})");
        Console.WriteLine($"  Scientist poisoned (total):      {100.0 * scientistDied / TotalRuns,6:F2}% ({scientistDied})");
        Console.WriteLine();
        Console.WriteLine("Ontological Invariants:");
        Console.WriteLine($"  Actuality immutability violations (dead->alive): {immutabilityViolations}  (expected: 0)");
        Console.WriteLine($"  Closed-box photon leaks (t < 30):                {boxLeaksBeforeOpen}  (expected: 0)");
    }

    private static void BackWallSweep(Random rnd, int TotalRuns) {
        Console.WriteLine();
        Console.WriteLine("=== Back Wall Sweep ===");
        Console.WriteLine();

        Console.WriteLine(
            $"{"Wall",5} " +
            $"{"CatDie%",8} " +
            $"{"Alive%",8} " +
            $"{"Dead%",8} " +
            $"{"Watch%",8} " +
            $"{"Late%",8} " +
            $"{"SciDead%",8}");

        Console.WriteLine(new string('-', 80));

        for (int wallPosition = -20; wallPosition <= 10; wallPosition++) {
            int catAliveSeenAlive = 0;
            int catDeadSeenDead = 0;
            int catDiedWhileWatched = 0;
            int catDiedAfterLastPhoton = 0;
            int scientistDied = 0;
            int immutabilityViolations = 0;
            int boxLeaksBeforeOpen = 0;

            for (int run = 0; run < TotalRuns; run++) {
                var backwall = new BoxWall(wallPosition, 0);
                var atom = new Atom(0);
                var geigercounter = new GeigerCounter(5, 0);
                var vial = new Vial(10, 0);
                var cat = new Cat(15, 0);
                var lid = new BoxWall(20, 0);
                var scientist = new Scientist(25, 0);
                var universe = new Universe(rnd);
                universe.AddEntity(backwall);
                universe.AddEntity(atom);
                universe.AddEntity(geigercounter);
                universe.AddEntity(vial);
                universe.AddEntity(cat);
                universe.AddEntity(lid);
                universe.AddEntity(scientist);
                universe.CanRaysInteract = CanInteract;
                universe.CanRaysInteract = CanInteract;
                universe.OnNextIteration += OnNextIteration;
                universe.OnActualize += OnActualize;
                for (int i = 0; i < 50; i++) {
                    if (i < 30 && (scientist.ObservedAliveCat || scientist.ObservedDeadCat)) {
                        boxLeaksBeforeOpen++;
                        break;
                    }
                    if (i == 30) {
                        universe.RemoveEntity(lid);
                    }
                    universe.Evolve();
                }
                if (scientist.ObservedDeadCat && !cat.IsDead) immutabilityViolations++;
                if (scientist.IsDead) scientistDied++;
                if (scientist.ObservedAliveCat && scientist.ObservedDeadCat) {
                    catDiedWhileWatched++;
                } else if (scientist.ObservedDeadCat) {
                    catDeadSeenDead++;
                } else if (scientist.ObservedAliveCat && cat.IsDead) {
                    catDiedAfterLastPhoton++;
                } else if (scientist.ObservedAliveCat) {
                    catAliveSeenAlive++;
                }
            }

            double alivePct = 100.0 * catAliveSeenAlive / TotalRuns;
            double deadPct = 100.0 * catDeadSeenDead / TotalRuns;
            double watchPct = 100.0 * catDiedWhileWatched / TotalRuns;
            double latePct = 100.0 * catDiedAfterLastPhoton / TotalRuns;
            double catDeathPct = deadPct + watchPct + latePct;
            double scientistDeadPct = 100.0 * scientistDied / TotalRuns;

            Console.WriteLine($"{wallPosition,5} " + $"{catDeathPct,8:F2} " + $"{alivePct,8:F2} " + $"{deadPct,8:F2} " + $"{watchPct,8:F2} " + $"{latePct,8:F2} " + $"{scientistDeadPct,8:F2}");
            if (immutabilityViolations != 0 || boxLeaksBeforeOpen != 0) {
                Console.WriteLine($"*** INVARIANT FAILURE @ wall={wallPosition} " + $"immutability={immutabilityViolations} " + $"leaks={boxLeaksBeforeOpen}");
            }
        }
    }
}
