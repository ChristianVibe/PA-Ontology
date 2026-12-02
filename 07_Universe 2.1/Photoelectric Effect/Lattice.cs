public class Lattice(double spacetime) : Entity<Lattice.Future>(spacetime) {
    public enum Future { Reflect, Heat }
    public double ThermalEnergy { get; private set; }
    public double BindingEnergyDeficit { get; set; }

    public override void Respawn() {
        base.Respawn();
        AddRay(new Ray<Future>(Future.Heat, Spacetime, 0));
        AddRay(new Ray<Future>(Future.Heat, Spacetime, 0));
        AddRay(new Ray<Future>(Future.Reflect, Spacetime, 0));
        AddRay(new Ray<Future>(Future.Reflect, Spacetime, 0));
        AddRay(new Ray<Future>(Future.Reflect, Spacetime, 0));
    }

    public void AddHeat(double energy) {
        ThermalEnergy += energy;
    }
}
