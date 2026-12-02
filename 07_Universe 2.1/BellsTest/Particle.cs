public class ParticleRay(Particle.Future future, double modalTime, double modalVelocity, Vector orientation) : Ray<Particle.Future>(future, modalTime, modalVelocity) {
    public readonly Vector Orientation = Vector.Normalize(orientation);
}

public class Particle(double spacetime, double modalVelocity, int numberOfRays, Scientist owner, Random rnd) : Entity<Particle.Future>(spacetime) {
    public enum Future { Detect }
    public Scientist Owner => owner;

    public double ModalVelocity => modalVelocity;

    public override void Respawn() {
        base.Respawn();
        for (int i = 0; i < numberOfRays; i++) {
            AddRay(new ParticleRay(Future.Detect, Spacetime, modalVelocity, rnd.RandomUnitVector()));
        }
    }
}
