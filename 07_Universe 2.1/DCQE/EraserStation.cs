public class EraserStationRay(EraserStation.Future future, double modalTime, double modalVelocity, IdlerDetector idlerDetector) : Ray<EraserStation.Future>(future, modalTime, modalVelocity) {
    public IdlerDetector IdlerDetector => idlerDetector;
}

public class EraserStation(double spacetime) : Entity<EraserStation.Future>(spacetime) {
    public enum Future { Detect }

    public override void Respawn() {
        // Delayed station at distance t = 6 (3x further than ScreenD0!)
        foreach (IdlerDetector idlerDetector in Enum.GetValues<IdlerDetector>()) {
            for (int k = 0; k < 200; k++) AddRay(new EraserStationRay(Future.Detect, Spacetime, 0, idlerDetector));
        }
    }
}
