using System.Diagnostics;
using System.Globalization;
namespace GhZRotation;

public static class Main {
    public static class Program {
        // Usage: dotnet run -- [seed] [runs]
        public static void Main(string[] args) {
            int seed = args.Length > 0 && int.TryParse(args[0], out var seedArg) ? seedArg : Random.Shared.Next();
            int numberOfRuns = args.Length > 1 && int.TryParse(args[1], out var runsArg) ? runsArg : 1000;
            // The apparatuses should ideally be reinitialized after each run.
            // numberOfApparatusChanges is a performance optimization, since constructing an apparatus is an 
            // expensive operation
            int numberOfApparatusChanges = 1;
            int numberOfRays = 1000000;
            const double hitbox = 0.03;
            var rnd = new Random(seed);
            Console.WriteLine($"seed={seed} runs={numberOfRuns}  (reproduce with: dotnet run -- {seed} {numberOfRuns})");
            Console.WriteLine();
            List<Apparatus>? apparatuses = null;
            var universe = new Universe(rnd);
            var emitter = new Emitter(universe, rnd);
            var combinations = new Dictionary<(string setting, string result), int>();
            var nullTrials = 0;
            for (int i = 0; i < numberOfRuns; i++) {
                if (i % (numberOfRuns / numberOfApparatusChanges) == 0) {
                    apparatuses = CreateApparatuses(numberOfRays, rnd);
                }
                Console.Write($"run {i + 1} of {numberOfRuns}\r");
                var (aliceBundle, bobBundle, charliesBundle) = emitter.Emit();
                var tests = new List<(Particle particle, Apparatus apparatus)> {
                    (aliceBundle, apparatuses!.RandomChoice(rnd)!),
                    (bobBundle, apparatuses!.RandomChoice(rnd)!),
                    (charliesBundle, apparatuses!.RandomChoice(rnd)!)
                };
                var results = new List<int?>();
                foreach (var (particle, apparatus) in tests) {
                    var result = universe.ActualizeAndAlign(apparatus, particle, hitbox);
                    if (result != null) {
                        results.Add(result);
                    } else {
                        nullTrials++;
                        break;
                    }
                }
                if (results.Count == 3) {
                    Debug.Assert(universe.Entanglements.Count == 0);
                    var measurements = tests.Zip(results, (a, r) => new { Setting = a.apparatus.Name, Result = r == 1 ? '0' : '1' }).ToList();
                    var setting = string.Concat(measurements.Select(m => m.Setting));
                    var resultString = string.Concat(measurements.Select(m => m.Result));
                    if (combinations.TryGetValue((setting, resultString), out int count)) {
                        combinations[(setting, resultString)] = count + 1;
                    } else {
                        combinations[(setting, resultString)] = 1;
                    }
                } else {
                    // the particles should already have been removed unless it is a null trial
                    universe.Entanglements.Remove(aliceBundle);
                    universe.Entanglements.Remove(bobBundle);
                    universe.Entanglements.Remove(charliesBundle);
                }
            }

            // Exact GHZ prediction for every setting that occurred (see Expected below).
            var expected = combinations.Keys.Select(k => k.setting).Distinct()
                .ToDictionary(s => s, s => Expected(s));

            var allResults = new[] { "000", "001", "010", "011", "100", "101", "110", "111" };

            void PrintTable(Func<string, bool> include) {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("distribution (% of runs per setting, . = never observed)");
                Console.WriteLine($"set     n  {string.Join(" ", allResults.Select(r => r.PadLeft(5)))}");
                Console.ResetColor();
                foreach (var group in combinations
                    .Where(k => include(k.Key.setting))
                    .GroupBy(k => k.Key.setting)
                    .OrderBy(g => g.Key)) {
                    int total = group.Sum(k => k.Value);

                    var measured = allResults.Select(r => {
                        combinations.TryGetValue((group.Key, r), out int c);
                        return c == 0
                            ? ".".PadLeft(5)
                            : (100.0 * c / total).ToString("F1", CultureInfo.InvariantCulture).PadLeft(5);
                    });

                    Console.WriteLine(
                        $"{group.Key} {total,5}  {string.Join(" ", measured)}");

                }
                Console.WriteLine();
            }

            PrintTable(s => !s.Contains('A') && !s.Contains('B'));
            PrintTable(s => s.Contains('A') && !s.Contains('B'));
            PrintTable(s => !s.Contains('A') && s.Contains('B'));
            PrintTable(s => s.Contains('A') && s.Contains('B'));

            PrintChiSquare(combinations, expected, allResults);
            Console.WriteLine();

            // Parity rules
            int xxx = Count(combinations, (s, r) => s == "XXX" && Parity(r) != 0);
            int xyy = Count(combinations, (s, r) => (s == "XYY" || s == "YXY" || s == "YYX") && Parity(r) != 1);
            int zzz = Count(combinations, (s, r) => s == "ZZZ" && r != "000" && r != "111");
            int zz = Count(combinations, (s, r) => {
                var idx = Enumerable.Range(0, 3).Where(i => s[i] == 'Z').ToList();
                return idx.Count == 2 && r[idx[0]] != r[idx[1]];
            });
            Console.WriteLine($"violations: XXX parity={xxx}, XYY-type parity={xyy}, ZZZ={zzz}, ZZ pairs={zz}");

            // Max deviation of observed frequency from the exact GHZ prediction, over all 8 outcomes per setting
            double maxDev = 0;
            string worst = "";
            foreach (var g in combinations.GroupBy(k => k.Key.setting)) {
                int total = g.Sum(k => k.Value);
                var exp = expected[g.Key];
                for (int i = 0; i < 8; i++) {
                    combinations.TryGetValue((g.Key, allResults[i]), out int c);
                    double dev = Math.Abs(100.0 * c / total - exp[i]);
                    if (dev > maxDev) { maxDev = dev; worst = $"{g.Key}/{allResults[i]}"; }
                }
            }
            Console.WriteLine($"max deviation from exact GHZ: {maxDev.ToString("F3", CultureInfo.InvariantCulture)} percentage points (at {worst})");

            // Check that the distribution of results is symmetric under permutations of the parties
            var perms = new int[][] { [0, 1, 2], [0, 2, 1], [1, 0, 2], [1, 2, 0], [2, 0, 1], [2, 1, 0] };
            var totals = combinations.GroupBy(k => k.Key.setting).ToDictionary(g => g.Key, g => g.Sum(k => k.Value));
            double maxZ = 0;
            int symComparisons = 0;
            foreach (var kvp in combinations) {
                var (s, r) = kvp.Key;
                foreach (var p in perms) {
                    string s2 = new([.. p.Select(i => s[i])]);
                    string r2 = new([.. p.Select(i => r[i])]);
                    if (s2 == s && r2 == r) continue;   // comparing a cell with itself tells us nothing
                    combinations.TryGetValue((s2, r2), out int c2);
                    int n1 = totals[s], n2 = totals[s2];
                    double pooled = (double)(kvp.Value + c2) / (n1 + n2);
                    double se = Math.Sqrt(pooled * (1 - pooled) * (1.0 / n1 + 1.0 / n2));
                    if (se > 0) {
                        maxZ = Math.Max(maxZ, Math.Abs((double)kvp.Value / n1 - (double)c2 / n2) / se);
                        symComparisons++;
                    }
                }
            }
            Console.WriteLine($"order symmetry: max difference {maxZ.ToString("F2", CultureInfo.InvariantCulture)} standard errors over {symComparisons} comparisons, Bonferroni p = {FormatP(BonferroniP(maxZ, symComparisons))}");

            // Check that the distribution of results is consistent with no-signaling
            var settings = totals.Keys.ToList();
            var subsets = new int[][] { [0], [1], [2], [0, 1], [0, 2], [1, 2] };
            double maxZns = 0;
            int nsComparisons = 0;
            foreach (var A in subsets) {
                string Proj(string x) => new([.. A.Select(i => x[i])]);

                // count outcomes of the subset, per full setting string
                var marg = new Dictionary<(string full, string rA), int>();
                foreach (var kvp in combinations) {
                    var key = (kvp.Key.setting, Proj(kvp.Key.result));
                    marg[key] = marg.GetValueOrDefault(key) + kvp.Value;
                }
                var rAs = marg.Keys.Select(k => k.rA).Distinct().ToList();

                // settings that agree on the subset should give identical marginals
                foreach (var group in settings.GroupBy(Proj)) {
                    var full = group.ToList();
                    foreach (var rA in rAs) {
                        for (int a = 0; a < full.Count; a++) {
                            for (int b = a + 1; b < full.Count; b++) {
                                int n1 = totals[full[a]], n2 = totals[full[b]];
                                marg.TryGetValue((full[a], rA), out int c1);
                                marg.TryGetValue((full[b], rA), out int c2);
                                double pooled = (double)(c1 + c2) / (n1 + n2);
                                double se = Math.Sqrt(pooled * (1 - pooled) * (1.0 / n1 + 1.0 / n2));
                                if (se > 0) {
                                    maxZns = Math.Max(maxZns, Math.Abs((double)c1 / n1 - (double)c2 / n2) / se);
                                    nsComparisons++;
                                }
                            }
                        }
                    }
                }
            }
            Console.WriteLine($"no-signaling: max marginal difference {maxZns.ToString("F2", CultureInfo.InvariantCulture)} standard errors over {nsComparisons} comparisons, Bonferroni p = {FormatP(BonferroniP(maxZns, nsComparisons))}");
            Console.WriteLine("(Bonferroni p is conservative here: the comparisons overlap, so a value near 1 is normal and only p < 0.05 is suspicious.)");
            Console.WriteLine($"Null trials: {nullTrials}");
        }

        private static List<Apparatus> CreateApparatuses(int numberOfRays, Random rnd) {
            var xSetting = new Vector(1, 0, 0);
            var ySetting = new Vector(0, 1, 0);
            var zSetting = new Vector(0, 0, 1);
            var aSetting = new Vector(Math.Sqrt(2) / 2, Math.Sqrt(2) / 2, 0);
            var bSetting = new Vector(Math.Sqrt(2) / 2, 0, Math.Sqrt(2) / 2);
            var xApparatus = new Apparatus('X', xSetting, numberOfRays, rnd);
            var yApparatus = new Apparatus('Y', ySetting, numberOfRays, rnd);
            var zApparatus = new Apparatus('Z', zSetting, numberOfRays, rnd);
            var aApparatus = new Apparatus('A', aSetting, numberOfRays, rnd);
            var bApparatus = new Apparatus('B', bSetting, numberOfRays, rnd);
            return [xApparatus, yApparatus, zApparatus, aApparatus, bApparatus];

        }

        // ---- p-value helpers -------------------------------------------------

        static string FormatP(double p) => p.ToString("G3", CultureInfo.InvariantCulture);

        // Two-sided p-value of a standard normal z: erfc(z / sqrt 2) = Q(1/2, z^2 / 2).
        static double TwoSidedP(double z) => GammaQ(0.5, z * z / 2.0);

        // p-value of the largest of m comparisons (Bonferroni, capped at 1).
        static double BonferroniP(double z, int m) => Math.Min(1.0, m * TwoSidedP(z));

        // Upper tail of the chi-square distribution: P(X >= chi2) with df degrees of freedom.
        static double ChiSquareP(double chi2, int df) => df <= 0 ? 1.0 : GammaQ(df / 2.0, chi2 / 2.0);

        // Regularized upper incomplete gamma function Q(a, x) (series / continued fraction).
        static double GammaQ(double a, double x) {
            if (x <= 0) return 1.0;
            double logPrefix = -x + a * Math.Log(x) - LogGamma(a);
            if (x < a + 1) {
                double ap = a, sum = 1.0 / a, del = sum;
                for (int n = 0; n < 1000; n++) {
                    ap += 1;
                    del *= x / ap;
                    sum += del;
                    if (Math.Abs(del) < Math.Abs(sum) * 1e-15) break;
                }
                return 1.0 - sum * Math.Exp(logPrefix);
            } else {
                const double tiny = 1e-300;
                double b = x + 1 - a, c = 1.0 / tiny, d = 1.0 / b, h = d;
                for (int i = 1; i < 1000; i++) {
                    double an = -i * (i - a);
                    b += 2;
                    d = an * d + b; if (Math.Abs(d) < tiny) d = tiny;
                    c = b + an / c; if (Math.Abs(c) < tiny) c = tiny;
                    d = 1.0 / d;
                    double delta = d * c;
                    h *= delta;
                    if (Math.Abs(delta - 1.0) < 1e-15) break;
                }
                return Math.Exp(logPrefix) * h;
            }
        }

        // Lanczos approximation of ln Gamma(x), accurate to about 1e-10.
        static double LogGamma(double x) {
            double[] coef = [76.18009172947146, -86.50532032941677, 24.01409824083091, -1.231739572450155, 0.1208650973866179e-2, -0.5395239384953e-5];
            double y = x, tmp = x + 5.5;
            tmp -= (x + 0.5) * Math.Log(tmp);
            double ser = 1.000000000190015;
            foreach (var c in coef) ser += c / ++y;
            return -tmp + Math.Log(2.5066282746310005 * ser / x);
        }

        // Measurement axes as (polar angle, azimuth) in degrees on the Bloch sphere.
        static readonly Dictionary<char, (double theta, double phi)> Axes = new() {
            ['X'] = (90, 0),
            ['Y'] = (90, 90),
            ['Z'] = (0, 0),
            ['A'] = (90, 45),
            ['B'] = (45, 0),
        };

        // Exact GHZ prediction (in %) for a 3-letter setting, ordered 000,001,...,111.
        // P(r1r2r3) = 1/2 * | prod_i <r_i|0> + prod_i <r_i|1> |^2
        static double[] Expected(string setting) {
            var result = new double[8];
            for (int outcome = 0; outcome < 8; outcome++) {
                Complex amp0 = new(1, 0);
                Complex amp1 = new(1, 0);
                for (int i = 0; i < 3; i++) {
                    int r = (outcome >> (2 - i)) & 1;      // leftmost party = most significant bit
                    var (theta, phi) = Axes[setting[i]];
                    double t = theta * Math.PI / 360.0;     // theta / 2 in radians
                    double p = phi * Math.PI / 180.0;
                    Complex e = Complex.FromPolarCoordinates(1, -p);   // e^{-i phi}
                    if (r == 0) {
                        amp0 *= Math.Cos(t);
                        amp1 *= e * Math.Sin(t);
                    } else {
                        amp0 *= Math.Sin(t);
                        amp1 *= -e * Math.Cos(t);
                    }
                }
                double mag = (amp0 + amp1).Magnitude;
                double prob = 0.5 * mag * mag;
                result[outcome] = prob < 1e-9 ? 0.0 : 100.0 * prob;
            }
            return result;
        }

        // Per-setting chi-square against the exact distribution. Counts in cells with
        // zero expected probability are reported as hard violations.
        static void PrintChiSquare(Dictionary<(string setting, string result), int> combinations,
                                   Dictionary<string, double[]> expected, string[] allResults) {
            var rows = new List<(string setting, int n, double chi2, int df, double p, int forbidden)>();
            foreach (var g in combinations.GroupBy(k => k.Key.setting)) {
                int n = g.Sum(k => k.Value);
                var exp = expected[g.Key];
                double chi2 = 0;
                int df = -1, forbidden = 0;
                for (int i = 0; i < 8; i++) {
                    combinations.TryGetValue((g.Key, allResults[i]), out int obs);
                    if (exp[i] == 0) { forbidden += obs; continue; }
                    double e = n * exp[i] / 100.0;
                    chi2 += (obs - e) * (obs - e) / e;
                    df++;
                }
                rows.Add((g.Key, n, chi2, df, ChiSquareP(chi2, df), forbidden));
            }
            // A perfect simulation gives uniform p-values, so the smallest of m of them is
            // expected to be around 1/m. Only a p-value below 0.05/m (Bonferroni) is evidence of a bug.
            double alpha = 0.05 / rows.Count;
            Console.WriteLine($"chi-square vs exact GHZ, {rows.Count} settings, worst 12 by p-value");
            Console.WriteLine($"(fail = p < {alpha.ToString("G2", CultureInfo.InvariantCulture)}, i.e. 5% family-wise after Bonferroni, or any forbidden outcome):");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"      (% of runs)       {string.Join(" ", allResults.Select(r => r.PadLeft(5)))}");
            Console.ResetColor();
            foreach (var (setting, n, chi2, df, p, forbidden) in rows.OrderBy(x => x.p).Take(12)) {
                Console.WriteLine($"  {setting} n={n,5} chi2={chi2.ToString("F1", CultureInfo.InvariantCulture),6} df={df} p={FormatP(p),-9} forbidden={forbidden}");

                var obsCells = allResults.Select(r => {
                    combinations.TryGetValue((setting, r), out int c);
                    return c == 0
                        ? ".".PadLeft(5)
                        : (100.0 * c / n).ToString("F1", CultureInfo.InvariantCulture).PadLeft(5);
                });
                Console.WriteLine($"      obs               {string.Join(" ", obsCells)}");

                Console.ForegroundColor = ConsoleColor.Red;
                var expCells = expected[setting].Select(v =>
                    v == 0
                        ? ".".PadLeft(5)
                        : v.ToString("F1", CultureInfo.InvariantCulture).PadLeft(5));
                Console.WriteLine($"      exp               {string.Join(" ", expCells)}");
                Console.ResetColor();
            }
            int bad = rows.Count(x => x.p < alpha || x.forbidden > 0);
            int below05 = rows.Count(x => x.p < 0.05);
            int below01 = rows.Count(x => x.p < 0.01);
            Console.WriteLine($"settings failing: {bad} of {rows.Count}");
            Console.WriteLine($"p < 0.05 in {below05} settings (about {(0.05 * rows.Count).ToString("F1", CultureInfo.InvariantCulture)} expected by chance); " +
                              $"p < 0.01 in {below01} (about {(0.01 * rows.Count).ToString("F1", CultureInfo.InvariantCulture)} expected)");
        }

        private static int Count(Dictionary<(string, string), int> combinations, Func<string, string, bool> bad) => combinations.Where(k => bad(k.Key.Item1, k.Key.Item2)).Sum(k => k.Value);
        private static int Parity(string r) => r.Count(c => c == '1') % 2;
    }
}