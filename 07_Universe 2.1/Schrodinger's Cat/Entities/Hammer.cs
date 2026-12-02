public class Hammer(double spacetime, double modalVelocity) : Entity<Hammer.Future>(spacetime) {
    public enum Future { Hit }
    public override void Respawn() {
        base.Respawn();
        AddRay(new(Future.Hit, Spacetime, modalVelocity));
    }
}
