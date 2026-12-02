namespace GhZRotation;

public static class Extensions {
    // using the Marsaglia method to generate a random vector
    public static Vector RandomUnitVector(this Random rnd) {
        while (true) {
            var u = 2 * rnd.NextDouble() - 1;
            var v = 2 * rnd.NextDouble() - 1;
            var s = u * u + v * v;
            if (s < 1 && s != 0) {
                var k = Math.Sqrt(1 - s);
                return new Vector(2 * u * k, 2 * v * k, 1 - 2 * s);
            }
        }
    }

    public static T? RandomChoice<T>(this List<T> source, Random rng) {
        return source.Count > 0 ? source[rng.Next(source.Count)] : default;
    }
}
