using System.Numerics;

public static class Extentions {
    public static T Random<T>(this IList<T> list, Random rnd) => list[rnd.Next(list.Count)];
    public static IEnumerable<T> Randomize<T>(this IEnumerable<T> list, Random rnd) => list.ToList().OrderBy(_ => rnd.NextDouble());

    // using the Marsaglia method to generate a random vector
    public static Vector RandomUnitVector(this Random rng) {
        while (true) {
            var u = 2 * rng.NextDouble() - 1;
            var v = 2 * rng.NextDouble() - 1;
            var s = u * u + v * v;
            if (s < 1 && s != 0) {
                var k = Math.Sqrt(1 - s);
                return new Vector(2 * u * k, 2 * v * k, 1 - 2 * s);
            }
        }
    }

}
