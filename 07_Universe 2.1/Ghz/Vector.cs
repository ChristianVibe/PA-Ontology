namespace GhZRotation;

public record Vector(double X, double Y, double Z) {
    public static double Dot(Vector a, Vector b) => (a.X * b.X) + (a.Y * b.Y) + (a.Z * b.Z);
    public static Vector operator *(Vector a, double k) => new(a.X * k, a.Y * k, a.Z * k);
}
