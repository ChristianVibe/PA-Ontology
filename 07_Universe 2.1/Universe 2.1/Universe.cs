public class Universe(Random rnd) {
    public Func<Entity, Entity, bool>? CanEntitiesInteract = null;
    public Func<Entity, Ray, Entity, Ray, bool>? CanRaysInteract = null;
    public event Action<Universe, Random>? OnNextIteration;
    public event Action<Universe, Entity, Ray, Entity, Ray, Entanglement?, Entanglement?>? OnActualize;
    private readonly List<Entity> Entities = [];
    private readonly Dictionary<Entity, Entanglement> Entanglements = [];
    public void AddEntity(Entity entity) {
        System.Diagnostics.Debug.Assert(!Entities.Contains(entity));
        Entities.Add(entity);
    }

    public void RemoveEntity(Entity entity) {
        Entities.Remove(entity);
        Entanglements.Remove(entity);
    }

    public IEnumerable<T> Get<T>() => Entities.OfType<T>().ToList();

    public void AddEntanglement(Entanglement entanglement) {
        foreach (var entity in entanglement.EntangledEntities) {
            Entanglements[entity] = entanglement;
            if (!Entities.Contains(entity)) {
                Entities.Add(entity);
            }
        }
    }

    public void RemoveEntanglement(Entanglement entanglement) {
        foreach (var entity in entanglement.EntangledEntities) {
            Entanglements.Remove(entity);
        }
    }

    private bool CanRaysInteractAtSpacetimeCoordinate(Entity a, Ray ra, Entity b, Ray rb) => Math.Abs(ra.ModalTime - rb.ModalTime) <= 1e-9 && ((CanRaysInteract == null || CanRaysInteract(a, ra, b, rb) || CanRaysInteract(b, rb, a, ra)));

    public void Evolve() {
        OnNextIteration?.Invoke(this, rnd);
        var rays = Entities.SelectMany(e => e.GetRays(), (e, r) => (entity: e, ray: r)).Randomize(rnd).ToList();
        foreach (var (entity, ray) in rays) {
            ray.ModalTime += ray.ModalVelocity;
        }
        foreach (var (entity, ray) in rays) {
            if (ray.Resolved || ray.Pruned) continue;
            var otherentities = Entities.Where(e => CanEntitiesInteract == null || CanEntitiesInteract(entity, e) || CanEntitiesInteract(e, entity)).ToList();
            var others = otherentities.SelectMany(e => e.GetRays(), (e, r) => (entity: e, ray: r)).Where(other => !other.ray.Resolved && !other.ray.Pruned && CanRaysInteractAtSpacetimeCoordinate(entity, ray, other.entity, other.ray)).ToList();
            if (others.Count != 0) {
                var (other, otherRay) = others.Random(rnd);
                var candidate = CanRaysInteract == null || CanRaysInteract(entity, ray, other, otherRay) ? (entity, ray, other, otherRay) : (other, otherRay, entity, ray);
                ray.Resolved = true;
                otherRay.Resolved = true;
                entity.RemoveRay(ray);
                entity.Resolutions.Add(candidate);
                other.RemoveRay(otherRay);
                other.Resolutions.Add(candidate);
                if (entity.GetRays().Count == 0) {
                    var resolution = entity.Resolutions.Random(rnd);
                    Actualize(resolution.entity, resolution.ray, resolution.other, resolution.otherRay);
                } else if (other.GetRays().Count == 0) {
                    var resolution = other.Resolutions.Random(rnd);
                    Actualize(resolution.entity, resolution.ray, resolution.other, resolution.otherRay);
                }
            }
        }
    }

    private void Actualize(Entity entity, Ray ray, Entity other, Ray otherRay) {
        entity.Spacetime = ray.ModalTime;
        other.Spacetime = otherRay.ModalTime;
        var entityEntanglement = Entanglements.GetValueOrDefault(entity);
        var otherEntanglement = Entanglements.GetValueOrDefault(other);
        OnActualize?.Invoke(this, entity, ray, other, otherRay, entityEntanglement, otherEntanglement);
        var entanglements = new List<(Entanglement entanglement, Entity entity)>();
        if (entityEntanglement != null) {
            entanglements.Add((entityEntanglement, entity));
        }
        if (otherEntanglement != null) {
            entanglements.Add((otherEntanglement, other));
        }
        foreach (var e in entanglements) {
            e.entanglement.ParticleActualized(this, e.entity);
            e.entanglement.EntangledEntities.Remove(e.entity);
            Entanglements.Remove(e.entity);
            if (e.entanglement.EntangledEntities.Count() == 1) {
                e.entanglement.BeforeLastParticleActualized(this, e.entanglement.EntangledEntities.First());
            }
        }
        entity.Respawn();
        other.Respawn();
    }
}
