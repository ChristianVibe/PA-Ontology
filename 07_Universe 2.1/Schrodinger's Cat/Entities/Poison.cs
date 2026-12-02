public class Poison(double spacetime, double modalVelocity) : Entity<Poison.Future>(spacetime) {
    public enum Future { Kill }
    public override void Respawn() {
        base.Respawn();
        AddRay(new(Future.Kill, Spacetime, modalVelocity));
    }
}
