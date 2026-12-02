public record Vector(double X, double Y, double Z) {
    public static Vector Normalize(Vector a) => a.Length > 0 ? a / a.Length : Vector.Zero;
    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);
    public static Vector operator +(Vector a, Vector b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Vector operator -(Vector a, Vector b) => a + (-1 * b);
    public static Vector operator *(double a, Vector b) => new(a * b.X, a * b.Y, a * b.Z);
    public static Vector operator /(Vector a, double b) => (1 / b) * a;
    public static double Dot(Vector a, Vector b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
    public static Vector Zero => new(0, 0, 0);
}
