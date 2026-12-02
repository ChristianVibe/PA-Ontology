static class Extensions {
    // Weighted stochastic choice (used by actualization operator 𝒜)
    public static T StochasticChoice<T>(this IEnumerable<T> source, Func<T, double> weightSelector, Random rng) {
        double total = source.Sum(weightSelector);
        double pick = rng.NextDouble() * total;
        foreach (var item in source) {
            pick -= weightSelector(item);
            if (pick <= 0) {
                return item;
            }
        }
        return source.Last();
    }

    public static double NextDouble(this Random rng, double minValue, double maxValue) => minValue + rng.NextDouble() * (maxValue - minValue);
}
