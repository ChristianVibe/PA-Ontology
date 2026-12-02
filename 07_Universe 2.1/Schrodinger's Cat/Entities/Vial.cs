public class Vial(double spacetime, double modalVelocity) : Entity<Vial.Future>(spacetime) {
    public enum Future { Break }
    public bool IsBroken = false;

    public override void Respawn() {
        base.Respawn();
        if (!IsBroken) {
            AddRay(new(Future.Break, Spacetime, modalVelocity));
        }
    }
}