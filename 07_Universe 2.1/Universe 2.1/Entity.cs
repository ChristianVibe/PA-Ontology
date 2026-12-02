public abstract class Entity(double spacetime) {
    // this model of spacetime is greatly simplified. we have only one dimension standing in for both space and time
    public double Spacetime = spacetime;
    internal abstract IList<Ray> GetRays();
    internal readonly List<(Entity entity, Ray ray, Entity other, Ray otherRay)> Resolutions = [];
    public abstract void Respawn();
    internal abstract void RemoveRay(Ray ray);
}

public abstract class Entity<T> : Entity where T : Enum {
    internal readonly List<Ray<T>> Rays = [];
    public Entity(double spacetime) : base(spacetime) => Respawn();
    public void AddRay(Ray<T> ray) => Rays.Add(ray);
    public void AddRange(IEnumerable<Ray<T>> rays) => Rays.AddRange(rays);
    public void ClearRays() {
        foreach (var r in Rays) {
            r.Pruned = true;
        }
        foreach (var (entity, ray, other, otherRay) in Resolutions) {
            ray.Pruned = true;
            otherRay.Pruned = true;
        }
        Rays.Clear();
        Resolutions.Clear();
    }
    internal override IList<Ray> GetRays() => Rays.Cast<Ray>().ToList();
    public override void Respawn() => ClearRays();
    internal override void RemoveRay(Ray ray) {
        if (ray is Ray<T> typedRay) {
            Rays.Remove(typedRay);
            typedRay.Pruned = true;
        } else {
            throw new Exception();
        }
    }

    public IEnumerable<Ray<T>> GetAllRays() => Rays;
}
