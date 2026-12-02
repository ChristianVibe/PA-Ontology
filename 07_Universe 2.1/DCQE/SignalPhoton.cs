public class SignalRay(SignalPhoton.Future future, double modalTime, double modalVelocity, double screenY, double phase) : Ray<SignalPhoton.Future>(future, modalTime, modalVelocity) {
    public double ScreenY => screenY;
    public double Phase => phase;
}
public class SignalPhoton(double spacetime, Slit slit, double screenWidth, double slitSeparation, double screenDistance, double wavelength, Random rnd) : Entity<SignalPhoton.Future>(spacetime) {
    public enum Future { Absorb }
    public double? DetectedY { get; set; }
    public Slit ResolvedSlit => slit;
    public double ResolvedPhase { get; set; }

    public override void Respawn() {
        base.Respawn();
        // Populate Signal's modal possibilities weighted by local geometric path phase
        for (int i = 0; i < 60; i++) {
            double y = (rnd.NextDouble() - 0.5) * screenWidth;
            double envelope = Math.Exp(-(y * y) / 8.0); // Single-slit diffraction envelope
            if (rnd.NextDouble() > envelope) continue;
            double slitY = slit == Slit.Top ? slitSeparation / 2.0 : -slitSeparation / 2.0;
            double pathLen = Math.Sqrt(screenDistance * screenDistance + (y - slitY) * (y - slitY));
            double phase = (2.0 * Math.PI * pathLen / wavelength) % (2.0 * Math.PI);
            AddRay(new SignalRay(Future.Absorb, 0, 1, y, phase));
        }
    }
}
