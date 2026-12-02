public abstract class Ray(double modalTime, double modalVelocity) {
    // modal time is not spacetime - it is "at what point in spacetime would this happen, seen from the entity's perspective"
    public double ModalTime { get; internal set; } = modalTime;
    public double ModalVelocity => modalVelocity;
    internal bool Resolved = false;
    internal bool Pruned = false;
}

public class Ray<T>(T future, double modalTime, double modalVelocity) : Ray(modalTime, modalVelocity) where T : Enum {
    public T Future => future;
}
