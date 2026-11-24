using UnityEngine;

namespace LSystems
{
    /// <summary>
    /// The turtle's state S = (p, α) plus the step length d. A struct, so pushing it
    /// onto the branch stack stores a copy.
    /// </summary>
    public struct TurtleState
    {
        /// <summary>p: position in the generator's local space.</summary>
        public Vector3 position;

        /// <summary>Orientation; identity faces up (+Y), i.e. α = 90°.</summary>
        public Quaternion rotation;

        /// <summary>d: step length for F and f, restored by ].</summary>
        public float length;

        public TurtleState(Vector3 position, Quaternion rotation, float length)
        {
            this.position = position;
            this.rotation = rotation;
            this.length = length;
        }

        /// <summary>S₀: at the origin, facing up.</summary>
        public static TurtleState Initial(float length) =>
            new TurtleState(Vector3.zero, Quaternion.identity, length);

        /// <summary>ĥ: the unit heading, (0, 1, 0) rotated by the orientation.</summary>
        public Vector3 Heading => rotation * Vector3.up;

        public override string ToString() =>
            $"p = {position}, heading = {Heading}, d = {length}";
    }
}
