namespace GhZRotation;

public record Complex(double R, double C) {
    public static Complex operator +(Complex a, Complex b) => new(a.R + b.R, a.C + b.C);
    public static Complex operator -(Complex a) => new(-a.R, -a.C);
    public static Complex operator *(Complex a, double b) => new(a.R * b, a.C * b);
    public static Complex operator *(Complex a, Complex b) => new(a.R * b.R - a.C * b.C, a.R * b.C + a.C * b.R);
    public double Phase => Math.Atan2(C, R);
    public double Magnitude => Math.Sqrt(R * R + C * C);
    public static Complex FromPolarCoordinates(double magnitude, double phase) => new(magnitude * Math.Cos(phase), magnitude * Math.Sin(phase));
}
