// Spatial grid for efficient neighbor queries.
// A single possible trajectory in P.
enum Intersection {
    OutsideCanvas,
    AbsorbedAtBarrier,
    DetectedAtReceptor,
    DetectedAtWhichPath
}
