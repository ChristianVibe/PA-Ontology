public record Vector(double X, double Y) {
    public static double Distance(Vector a, Vector b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
    public static Vector operator +(Vector a, Vector b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector operator -(Vector a, Vector b) => new(a.X - b.X, a.Y - b.Y);
    public static Vector operator *(Vector a, double scalar) => new(a.X * scalar, a.Y * scalar);
    public static Vector operator /(Vector a, double scalar) => new(a.X / scalar, a.Y / scalar);
    public double Length => Math.Sqrt(LengthSquared);
    public double LengthSquared => X * X + Y * Y;
    public bool Inside(double xMin, double xMax, double yMin, double yMax) => X >= xMin && X <= xMax && Y >= yMin && Y <= yMax;

    // Local misalignment operator.
    // Computes the phase difference between two points using only the final segment.
    // Because waypoints are equidistant and the model is strictly local,
    // global path length does not contribute to interference.
    public static Vector Misalignment(Vector a, Vector b, double wavelength) {
        double phase = 2 * Math.PI * Distance(a, b) / wavelength;
        return new(Math.Cos(phase), Math.Sin(phase));
    }
}
