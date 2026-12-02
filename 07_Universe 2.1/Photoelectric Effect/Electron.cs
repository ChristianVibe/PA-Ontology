public class Electron(double spacetime, Lattice? lattice) : Entity<Electron.Future>(spacetime) {
    public enum Future { Escape, Bind }
    public readonly double WorkFunction = 13.6;
    public Lattice? Lattice = lattice;

    public double KineticEnergy { get; set; }
    public override void Respawn() {
        base.Respawn();
        if (Lattice != null) {
            AddRay(new Ray<Future>(Future.Escape, Spacetime, 0));
        }
    }
}
