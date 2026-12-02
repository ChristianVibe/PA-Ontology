public static class DcqeProgram {
    const int Trials = 1000;
    const int Bins = 21;
    const double ScreenWidth = 10.0;
    const double SlitSeparation = 2.0;
    const double Wavelength = 1.0;
    const double ScreenDistance = 2.0;  // Signal hits FIRST (t = 2)
    const double EraserDistance = 6.0;  // Idler hits LATER (t = 6 - delayed choice!)

    public static void Main() {
        var rnd = new Random(42);
        var totalHist = new int[Bins];
        var d1Hist = new int[Bins];
        var d2Hist = new int[Bins];
        var d3Hist = new int[Bins];
        var d4Hist = new int[Bins];

        for (int t = 0; t < Trials; t++) {
            Console.Write(t + "\r");
            var universe = new Universe(rnd) {
                CanEntitiesInteract  = CanEntitiesInteract,
                CanRaysInteract = CanRaysInteract
            };
            universe.OnActualize += OnActualize;

            var D0 = new Screen(ScreenDistance, Bins, ScreenWidth);
            var eraser = new EraserStation(EraserDistance);
            // emitter randomly emits an entangled pair from either slit 1 or 2
            // this implies that that trigger photon was actualized by the BBO and didn't stay in superposition as QM usually assumes
            var chosenSlit = rnd.Next(2) == 0 ? Slit.Top : Slit.Bottom;
            var signalPhoton = new SignalPhoton(0, chosenSlit, ScreenWidth, SlitSeparation, ScreenDistance, Wavelength, rnd);
            var idlerPhoton = new IdlerPhoton(0, chosenSlit);
            var entanglement = new DCQEEntanglement(signalPhoton, idlerPhoton, chosenSlit);
            entanglement.OnParticleActualized += (u, e) => OnEntanglementUpdate(u, e, entanglement);

            universe.AddEntity(D0);
            universe.AddEntity(eraser);
            universe.AddEntanglement(entanglement);

            // Evolve 6 modal ticks: Signal actualizes at t=2, Idler actualizes at t=6
            for (int step = 0; step < 6; step++) universe.Evolve();

            if (entanglement.SignalPhoton.DetectedY is double y && entanglement.IdlerPhoton.DetectedAt != IdlerDetector.None) {
                int bin = Math.Clamp((int)((y + ScreenWidth / 2.0) / ScreenWidth * Bins), 0, Bins - 1);
                totalHist[bin]++;
                switch (entanglement.IdlerPhoton.DetectedAt) {
                    case IdlerDetector.D1_ErasePlus: d1Hist[bin]++; break;
                    case IdlerDetector.D2_EraseMinus: d2Hist[bin]++; break;
                    case IdlerDetector.D3_TopOnly: d3Hist[bin]++; break;
                    case IdlerDetector.D4_BottomOnly: d4Hist[bin]++; break;
                }
            }
        }

        PrintAsciiHistogram("ALL D0 HITS (No Interference - Sum of all subsets)", totalHist);
        PrintAsciiHistogram("COINCIDENCE D0 & D1 (Erased, 0 phase -> Fringes!)", d1Hist);
        PrintAsciiHistogram("COINCIDENCE D0 & D2 (Erased, pi phase -> Anti-Fringes!)", d2Hist);
        PrintAsciiHistogram("COINCIDENCE D0 & D3 (Which-Path Top -> No Fringes)", d3Hist);
        PrintAsciiHistogram("COINCIDENCE D0 & D4 (Which-Path Bottom -> No Fringes)", d4Hist);
    }

    public static bool CanEntitiesInteract(Entity a, Entity b) => (a is SignalPhoton && b is Screen) || (a is IdlerPhoton && b is EraserStation);
    private static bool CanRaysInteract(Entity a, Ray ra, Entity b, Ray rb) {
        return a switch {
            SignalPhoton when b is Screen && ra is SignalRay signalRay && rb is ScreenRay screenRay => Math.Abs(signalRay.ScreenY - screenRay.Y) < ScreenWidth / Bins * 0.5,
            IdlerPhoton when b is EraserStation && ra is IdlerRay idlerRay && rb is EraserStationRay eraserStantioRay => idlerRay.Target == eraserStantioRay.IdlerDetector,
            _ => false,
        };
    }

    private static void OnActualize(Universe universe, Entity e1, Ray r1, Entity e2, Ray r2, Entanglement? entanglement1, Entanglement? entanglement2) {
        if (e1 is SignalPhoton signalPhoton && r1 is SignalRay signalRay && e2 is Screen) {
            signalPhoton.DetectedY = signalRay.ScreenY;
            signalPhoton.ResolvedPhase = signalRay.Phase;
            universe.RemoveEntity(signalPhoton);
        } else if (e1 is IdlerPhoton idlerPhoton && r1 is IdlerRay idlerRay && e2 is EraserStation) {
            idlerPhoton.DetectedAt = idlerRay.Target;
            universe.RemoveEntity(idlerPhoton);
        }
    }

    // Pruning Operator P: Signal actualizes FIRST at t=2 and constrains Idler's future rays!
    private static void OnEntanglementUpdate(Universe u, Entity cause, Entanglement entanglement) {
        if (cause is SignalPhoton signalPhoton && entanglement is DCQEEntanglement dcqeEntanglement) {
            var compatible = dcqeEntanglement.IdlerPhoton.GetAllRays()
                .Where(ir => ir.Slit == dcqeEntanglement.ChosenSlit)
                .Where(ir => ir.Target is IdlerDetector.D3_TopOnly or IdlerDetector.D4_BottomOnly ||
                             Math.Cos(ir.Phase - signalPhoton.ResolvedPhase) > 0.7)
                .ToList();
            dcqeEntanglement.IdlerPhoton.ClearRays();
            dcqeEntanglement.IdlerPhoton.AddRange(compatible.Count > 0 ? compatible : [new IdlerRay(IdlerPhoton.Future.Absorb, ScreenDistance, 1.0, dcqeEntanglement.ChosenSlit, dcqeEntanglement.ChosenSlit == Slit.Top ? IdlerDetector.D3_TopOnly : IdlerDetector.D4_BottomOnly, 0)]);
        }
    }

    private static void PrintAsciiHistogram(string title, int[] bins) {
        Console.WriteLine($"\n=== {title} ===");
        int max = Math.Max(1, bins.Max());
        for (int i = 0; i < bins.Length; i++) {
            int bar = (int)(35.0 * bins[i] / max);
            Console.WriteLine($"Bin {i,2}: {new string('#', bar)} ({bins[i]})");
        }
    }
}