public class ApparatusRay(Apparatus.Future future, double modalTime, double modalVelocity, Vector orientation, int value, double hitbox) : Ray<Apparatus.Future>(future, modalTime, modalVelocity) {
    public readonly Vector Orientation = Vector.Normalize(orientation);
    public int Value => value;

    internal bool IsCompatible(ParticleRay particleRay) =>
        Future == Apparatus.Future.Detect &&
        particleRay.Future == Particle.Future.Detect &&
        Vector.Dot(particleRay.Orientation, Orientation) > Math.Cos(hitbox);
}

public class Apparatus(double spacetime, int numberOfRays, Vector setting, Scientist owner, double hitbox, Random rnd) : Entity<Apparatus.Future>(spacetime) {
    public enum Future { Detect }

    public Vector Setting => setting;
    public Scientist Owner => owner;
    public int? Measurement { get; private set; } = null;

    public override void Respawn() {
        base.Respawn();
        // Intentional stochastic construction of apparatus: sample measurement‑ray densities per local weighting
        for (int i = 0; i < numberOfRays; i++) {
            var orientation = rnd.RandomUnitVector();
            var p = 0.5 * (1 + Vector.Dot(orientation, Setting));
            var outcome = new Random().NextDouble() < p ? +1 : -1;
            AddRay(new ApparatusRay(Future.Detect, Spacetime, 0, orientation, outcome, hitbox));
        }
    }

    internal void Measure(ApparatusRay apparatusRay) {
        Measurement = apparatusRay.Value;
    }
}
