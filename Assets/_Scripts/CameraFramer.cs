using UnityEngine;

namespace LSystems
{
    /// <summary>
    /// Moves the camera after every rebuild so the whole L-system is in view, keeping its rotation.
    /// Perspective distance: D = h / tan(θ/2) for half-height h, D = w / (a·tan(θ/2)) for half-width w.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFramer : MonoBehaviour
    {
        [Tooltip("The generator to frame. Found automatically if left empty.")]
        public LSystemGenerator target;

        [Tooltip("Extra space around the plant: 1 = touching the edges, 1.1 = 10% margin")]
        [Range(1f, 2f)] public float margin = 1.1f;

        private Camera cam;
        private bool subscribed;

        private void Awake() => cam = GetComponent<Camera>();

        private void OnEnable() => Subscribe();

        // Also called from Start, in case the target was assigned after OnEnable.
        private void Subscribe()
        {
            if (target == null)
                target = FindAnyObjectByType<LSystemGenerator>();
            if (target == null)
            {
                Debug.LogWarning("Camera framer: no L System Generator found in the scene, so the camera will not move.");
                return;
            }
            if (!subscribed) { target.Rebuilt += Frame; subscribed = true; }
        }

        private void OnDisable()
        {
            if (target != null && subscribed) { target.Rebuilt -= Frame; subscribed = false; }
        }

        private void Start()
        {
            Subscribe();
            Frame();
        }

        /// <summary>Fits the camera to the mesh's world-space bounding box.</summary>
        public void Frame()
        {
            if (target == null || cam == null)
                return;

            var filter = target.GetComponent<MeshFilter>();
            Mesh mesh = filter != null ? filter.sharedMesh : null;
            if (mesh == null || mesh.vertexCount == 0)
                return;

            // The 8 corners of the local bounding box, taken to world space by M.
            Bounds local = mesh.bounds;
            Matrix4x4 m = target.transform.localToWorldMatrix;
            Vector3 centre = m.MultiplyPoint3x4(local.center);

            Transform t = cam.transform;
            float halfWidth = 0f, halfHeight = 0f, halfDepth = 0f;

            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = local.center + Vector3.Scale(local.extents,
                    new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                Vector3 offset = m.MultiplyPoint3x4(corner) - centre;

                // Extent along each camera axis.
                halfWidth = Mathf.Max(halfWidth, Mathf.Abs(Vector3.Dot(offset, t.right)));
                halfHeight = Mathf.Max(halfHeight, Mathf.Abs(Vector3.Dot(offset, t.up)));
                halfDepth = Mathf.Max(halfDepth, Mathf.Abs(Vector3.Dot(offset, t.forward)));
            }

            halfWidth *= margin;
            halfHeight *= margin;

            float distance;
            if (cam.orthographic)
            {
                cam.orthographicSize = Mathf.Max(halfHeight, halfWidth / cam.aspect);
                distance = halfDepth + 10f;
            }
            else
            {
                float tanHalfFov = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
                distance = Mathf.Max(halfHeight / tanHalfFov,                  // D_h
                                     halfWidth / (tanHalfFov * cam.aspect))    // D_w
                           + halfDepth;
            }

            t.position = centre - t.forward * distance;
            cam.farClipPlane = Mathf.Max(cam.farClipPlane, distance + 2f * halfDepth + 10f);
        }
    }
}
