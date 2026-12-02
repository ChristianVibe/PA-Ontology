namespace GhZRotation;

public class Apparatus(char name, Vector setting, int numberOfRays, Random rnd) {
    public readonly Vector Setting = setting;
    public readonly char Name = name;
    private readonly MeasurementRay[] MeasurementRays = [.. Enumerable.Range(0, numberOfRays)
            .Select(_ => rnd.RandomUnitVector())
            .Select(o => {
                // This represents the assumption that the apparatus is not a classical deterministic device
                var pplus = 0.5 * (1 + Vector.Dot(o, setting));
                var result = rnd.NextDouble() < pplus ? 1 : -1;
                return new MeasurementRay(o.X, o.Y, o.Z, result);
            })
            .OrderBy(r => r.Z)];   // sorted by Z so the rays near a given ray can be found quickly

    public int? Measure(Particle particle, double hitbox, Random rnd) {
        var measuredRay = particle.RandomChoice(rnd)!;
        var measuredX = measuredRay.X;
        var measuredY = measuredRay.Y;
        var measuredZ = measuredRay.Z;
        double cosH = Math.Cos(hitbox);
        int lo = 0, hi = MeasurementRays.Length;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (MeasurementRays[mid].Z < measuredZ - hitbox) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        var candidates = new List<MeasurementRay>();
        for (int k = lo; k < MeasurementRays.Length && MeasurementRays[k].Z <= measuredZ + hitbox; k++) {
            var measurementRay = MeasurementRays[k];
            if (measurementRay.X * measuredX + measurementRay.Y * measuredY + measurementRay.Z * measuredZ > cosH) {
                candidates.Add(measurementRay);
            }
        }
        return candidates.RandomChoice(rnd)?.Result;
    }
}
