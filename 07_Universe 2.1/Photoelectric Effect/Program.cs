
public static class Program {
    public static void Main() {
        var rnd = new Random(42);
        var universe = new Universe(rnd) {
            CanEntitiesInteract = CanEntitiesInteract,
            CanRaysInteract = CanRaysInteract
        };
        universe.OnActualize += OnActualization;
        var lattice = new Lattice(5);
        universe.AddEntity(lattice);
        for (int i = 0; i < 10; i++) {
            universe.AddEntity(new Electron(5, lattice));
        }
        for (int i = 0; i < 10; i++) {
            universe.AddEntity(new Photon(0, 1, 100));
        }
        for (int i = 0; i < 10; i++) {
            universe.Evolve();
        }
        Console.WriteLine($"Bound: {universe.Get<Electron>().Count(e => e.Lattice != null)}");
        Console.WriteLine($"Free: {universe.Get<Electron>().Count(e => e.Lattice == null)}");
        Console.WriteLine($"Photons: {universe.Get<Photon>().Count()}");
        Console.WriteLine($"Energy stored in photons: {universe.Get<Photon>().Sum(l => l.Energy):0.0}");
        Console.WriteLine($"Thermal Energy stored in lattices: {universe.Get<Lattice>().Sum(l => l.ThermalEnergy):0.0}");
        Console.WriteLine($"Total Energy stored in electrons: {universe.Get<Electron>().Sum(e => e.KineticEnergy):0.0}");
        Console.WriteLine($"Energy lost to misalignment: {universe.Get<Lattice>().Sum(l => l.BindingEnergyDeficit):0.0} ({universe.Get<Electron>().Count(e => e.Lattice == null)}*13.6={universe.Get<Electron>().Count(e => e.Lattice == null) * 13.6:0.0})");
        Console.WriteLine($"Total energy: {universe.Get<Photon>().Sum(p => p.Energy) + universe.Get<Electron>().Sum(e => e.KineticEnergy) + universe.Get<Lattice>().Sum(l => l.ThermalEnergy) + universe.Get<Lattice>().Sum(l => l.BindingEnergyDeficit):0.0}");
    }

    private static void OnActualization(Universe universe, Entity entity1, Ray ray1, Entity entity2, Ray ray2, Entanglement? entanglement1, Entanglement? entanglement2) {
        if (entity1 is Photon photon && ray1 is Ray<Photon.Future> photonRay) {
            if (entity2 is Electron electron && ray2 is Ray<Electron.Future> electronRay && electronRay.Future == Electron.Future.Escape) {
                electron.KineticEnergy += photon.Energy - electron.WorkFunction;
                electron.Lattice!.BindingEnergyDeficit += electron.WorkFunction;
                electron.Lattice = null;
                universe.RemoveEntity(photon);
            } else if (entity2 is Lattice lattice && ray2 is Ray<Lattice.Future> latticeRay && latticeRay.Future == Lattice.Future.Heat) {
                lattice.AddHeat(photon.Energy);
                universe.RemoveEntity(photon);
            } else if (entity2 is Lattice lattice2 && ray2 is Ray<Lattice.Future> latticeRay2 && latticeRay2.Future == Lattice.Future.Reflect) {
                photon.ModalVelocity = -photon.ModalVelocity;
            }
        }
    }

    private static bool CanEntitiesInteract(Entity a, Entity b) => (a, b) switch {
        (Photon, Lattice) => true,
        (Photon, Electron) => true,
        _ => false
    };

    private static bool CanRaysInteract(Entity entity1, Ray ray1, Entity entity2, Ray ray2) {
        if (entity1 is Photon photon && ray1 is Ray<Photon.Future> photonRay && photonRay.Future == Photon.Future.Interact) {
            if (ray2 is Ray<Lattice.Future> latticeRay) {
                if (latticeRay.Future == Lattice.Future.Reflect || latticeRay.Future == Lattice.Future.Heat) {
                    return true;
                }
            }
            if (entity2 is Electron electron && ray2 is Ray<Electron.Future> electronRay) {
                if (electronRay.Future == Electron.Future.Escape && photon.Energy >= electron.WorkFunction) {
                    return true;
                }
            }
        }
        return false;
    }
}