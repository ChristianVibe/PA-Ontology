public abstract class Entanglement {
    public Entanglement(IEnumerable<Entity> entities) {
        EntangledEntities.AddRange(entities);
    }

    internal readonly List<Entity> EntangledEntities = [];
    public event Action<Universe, Entity>? OnParticleActualized;
    public event Action<Universe, Entity>? OnBeforeLastParticleActualized;

    internal void ParticleActualized(Universe universe, Entity entity) {
        OnParticleActualized?.Invoke(universe, entity);
    }
    internal void BeforeLastParticleActualized(Universe universe, Entity entity) {
        OnBeforeLastParticleActualized?.Invoke(universe, entity);
    }
}