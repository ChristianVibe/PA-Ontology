public class GeigerCounter(double spacetime, double modalVelocity) : Entity<GeigerCounter.Future>(spacetime) {
    public enum Future { Click }
    public override void Respawn() {
        base.Respawn();
        AddRay(new(Future.Click, Spacetime, modalVelocity));
        AddRay(new(Future.Click, Spacetime, modalVelocity));
        AddRay(new(Future.Click, Spacetime, modalVelocity));
        AddRay(new(Future.Click, Spacetime, modalVelocity));
        AddRay(new(Future.Click, Spacetime, modalVelocity));
    }
}
