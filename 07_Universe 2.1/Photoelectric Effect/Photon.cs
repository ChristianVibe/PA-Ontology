public class Photon(double spacetime, double modalVelocity, double energy) : Entity<Photon.Future>(spacetime) {
    public enum Future { Interact }
    public double ModalVelocity = modalVelocity;
    public double Energy => energy;

    public override void Respawn() {
        base.Respawn();
        AddRay(new Ray<Future>(Future.Interact, Spacetime, ModalVelocity));
    }
}
