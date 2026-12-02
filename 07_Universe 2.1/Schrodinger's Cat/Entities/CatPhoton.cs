public class CatPhoton(bool catIsDead, double spacetime, double modalVelocity) : Entity<CatPhoton.Future>(spacetime) {
    public enum Future { Absorb }
    public bool CatIsDead => catIsDead;

    public override void Respawn() {
        base.Respawn();
        AddRay(new(Future.Absorb, Spacetime, modalVelocity));
    }
}
