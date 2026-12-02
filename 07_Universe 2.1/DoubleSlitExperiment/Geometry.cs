class Geometry {
    public double CanvasSize;
    public double EmitterX;
    public double BarrierX;
    public double ReceptorX;
    public double SlitHalfHeight;
    public double SlitGap;
    public double CenterY => CanvasSize / 2;
    public double Slit1CenterY => CenterY - SlitGap / 2 - SlitHalfHeight;
    public double Slit2CenterY => CenterY + SlitGap / 2 + SlitHalfHeight;
    public double Slit1Top => Slit1CenterY - SlitHalfHeight;
    public double Slit1Bottom => Slit1CenterY + SlitHalfHeight;
    public double Slit2Top => Slit2CenterY - SlitHalfHeight;
    public double Slit2Bottom => Slit2CenterY + SlitHalfHeight;
}
