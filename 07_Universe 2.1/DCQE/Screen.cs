public class ScreenRay(Screen.Future future, double modalTime, double modalVelocity, double y) : Ray<Screen.Future>(future, modalTime, modalVelocity) {
    public double Y => y;
}

public class Screen(double spacetime, int bins, double width) : Entity<Screen.Future>(spacetime) {
    public enum Future { Detect }

    // Screen stays active with a continuous reservoir of detector rays at distance t = 2
    public override void Respawn() {
        for (int i = 0; i < bins; i++) {
            double y = -width / 2.0 + (i + 0.5) * (width / bins);
            for (int k = 0; k < 50; k++) AddRay(new ScreenRay(Future.Detect, Spacetime, 0, y));
        }
    }
}
