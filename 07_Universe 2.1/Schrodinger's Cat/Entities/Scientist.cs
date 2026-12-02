public class Scientist(double spacetime, double modalVelocity) : Entity<Scientist.Future>(spacetime) {
    public enum Future { ObserveAliveCat, ObserveDeadCat, Die }
    public bool ObservedAliveCat = false;
    public bool ObservedDeadCat = false;
    public bool IsDead = false;

    public override void Respawn() {
        base.Respawn();
        if (!IsDead) {
            AddRay(new(Future.ObserveAliveCat, Spacetime, modalVelocity));
            AddRay(new(Future.ObserveDeadCat, Spacetime, modalVelocity));
            AddRay(new(Future.Die, Spacetime, modalVelocity));
        }
    }
}
