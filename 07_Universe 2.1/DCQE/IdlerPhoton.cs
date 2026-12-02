public class IdlerRay(IdlerPhoton.Future future, double modalTime, double modalVelocity, Slit slit, IdlerDetector target, double phase) : Ray<IdlerPhoton.Future>(future, modalTime, modalVelocity) {
    public Slit Slit => slit;
    public IdlerDetector Target => target;
    public double Phase => phase;
}

public class IdlerPhoton(double spacetime, Slit slit) : Entity<IdlerPhoton.Future>(spacetime) {
    public enum Future { Absorb }

    public IdlerDetector DetectedAt { get; set; } = IdlerDetector.None;
    public new IEnumerable<IdlerRay> GetAllRays() => base.GetAllRays().Cast<IdlerRay>();
    public override void Respawn() {
        base.Respawn();
        // Populate Idler's modal possibilities (50% go to D3/D4 which-path, 50% to D1/D2 eraser)
        // Which-path branches (D3 for Top, D4 for Bottom)
        var wpDet = slit == Slit.Top ? IdlerDetector.D3_TopOnly : IdlerDetector.D4_BottomOnly;
        for (int i = 0; i < 30; i++) AddRay(new IdlerRay(Future.Absorb, 0, 1, slit, wpDet, 0));

        // Eraser branches (D1 and D2 accept BOTH slits, carrying 0 or pi relative phase)
        for (int i = 0; i < 30; i++) {
            AddRay(new IdlerRay(Future.Absorb, 0, 1.0, slit, IdlerDetector.D1_ErasePlus, 0.0));
            double d2Phase = slit == Slit.Top ? 0.0 : Math.PI;
            AddRay(new IdlerRay(Future.Absorb, 0, 1.0, slit, IdlerDetector.D2_EraseMinus, d2Phase));
        }
    }
}
