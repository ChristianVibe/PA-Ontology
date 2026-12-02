
public class BoxWall(double spacetime, double modalVelocity) : Entity<BoxWall.Future>(spacetime) {
    public enum Future { Absorb }
    public override void Respawn() {
        base.Respawn();
        AddRay(new(Future.Absorb, Spacetime, modalVelocity));
        AddRay(new(Future.Absorb, Spacetime, modalVelocity));
        AddRay(new(Future.Absorb, Spacetime, modalVelocity));
        AddRay(new(Future.Absorb, Spacetime, modalVelocity));
        AddRay(new(Future.Absorb, Spacetime, modalVelocity));
    }
}
