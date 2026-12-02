internal class BellsTestEntanglement : Entanglement {
    // The total spin of the entangled pair. This is updated when one of the particles is measured, to reflect the conservation of spin.
    private Vector TotalSpin = Vector.Zero;

    public BellsTestEntanglement(Particle alicesParticle, Particle bobsParticle) : base([alicesParticle, bobsParticle]){
        OnBeforeLastParticleActualized += BeforeLastParticleActualized;
    }

    internal void RegisterSpin(Vector vector) {
        TotalSpin += vector;
    }

    private void BeforeLastParticleActualized(Universe universe, Entity effect) {
        var pairedParticle = (Particle)effect;
        // this is a performance optimization. Ideally all rays that represented breaking of conservation would be pruned
        // instead of deleting all rays and adding a new
        pairedParticle.ClearRays();
        var remainingSpin = Vector.Zero - TotalSpin;
        pairedParticle.AddRay(new ParticleRay(Particle.Future.Detect, pairedParticle.Spacetime, pairedParticle.ModalVelocity, remainingSpin));
    }
}