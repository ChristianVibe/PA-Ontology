public class Emitter(double spacetime, double modalVelocity, Random rnd) {
    // Emits an entangled pair
    public Entanglement Emit(int numberOfRays) {
        var alicesParticle = new Particle(spacetime, modalVelocity, numberOfRays, Scientist.Alice, rnd);
        var bobsParticle = new Particle(spacetime, modalVelocity, numberOfRays, Scientist.Bob, rnd);
        var entanglement = new BellsTestEntanglement(alicesParticle, bobsParticle);
        return entanglement;
    }
}
