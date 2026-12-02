public class Cat(double spacetime, double modalVelocity) : Entity<Cat.Future>(spacetime) {
    public enum Future { Die }
    public bool IsDead = false;

    public override void Respawn() {
        base.Respawn();
        if (!IsDead) {
            AddRay(new(Future.Die, Spacetime, modalVelocity));
        }
    }
}
