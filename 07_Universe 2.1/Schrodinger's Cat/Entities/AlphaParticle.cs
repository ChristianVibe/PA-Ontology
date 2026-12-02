public class AlphaParticle(double spacetime, double modalVelocity) : Entity<AlphaParticle.Future>(spacetime) {
    public enum Future { LooseMomentum }
    public bool HasLostMomentum = false;
    public override void Respawn() {
        base.Respawn();
        if (!HasLostMomentum) {
            AddRay(new(Future.LooseMomentum, Spacetime, modalVelocity));
            AddRay(new(Future.LooseMomentum, Spacetime, -modalVelocity));
        }
    }
}
