using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LSystems
{
    /// <summary>
    /// Runs the pipeline: definition → <see cref="LSystemExpander"/> → <see cref="TurtleInterpreter"/>
    /// → <see cref="MeshBuilder"/>. The mesh is built in local space.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class LSystemGenerator : MonoBehaviour
    {
        [SerializeField]
        private LSystemDefinition definition = new LSystemDefinition();

        /// <summary>The system being drawn; setting it triggers a rebuild.</summary>
        public LSystemDefinition Definition
        {
            get => definition;
            set
            {
                definition = value;
                MarkDirty();
            }
        }

        /// <summary>Raised after every rebuild.</summary>
        public event Action Rebuilt;

        /// <summary>Iterations actually applied (fewer if the length cap was reached).</summary>
        public int IterationsDone { get; private set; }

        /// <summary>|μ|: symbols in the final word.</summary>
        public int WordLength { get; private set; }

        /// <summary>Lines drawn (the number of F commands).</summary>
        public int SegmentCount { get; private set; }

        public int VertexCount => 2 * SegmentCount;

        public bool Uses32BitIndices => mesh != null && mesh.indexFormat == IndexFormat.UInt32;

        /// <summary>Duration of the last rebuild in milliseconds.</summary>
        public double GenerationMilliseconds { get; private set; }

        private Mesh mesh;
        private bool dirty = true;

        /// <summary>Requests a rebuild on the next Update.</summary>
        public void MarkDirty() => dirty = true;

        private void OnEnable() => MarkDirty();

        // Meshes cannot be changed in OnValidate, so only flag the change.
        private void OnValidate()
        {
            MarkDirty();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.QueuePlayerLoopUpdate();
#endif
        }

        private void Update()
        {
            if (dirty)
                Rebuild();
        }

        /// <summary>Expands, interprets and builds the mesh, timing the whole pass.</summary>
        public void Rebuild()
        {
            dirty = false;

            if (definition == null)
                return;

            var timer = System.Diagnostics.Stopwatch.StartNew();

            string word = LSystemExpander.Expand(definition, out int iterationsDone);

            List<LineSegment> lines = TurtleInterpreter.Interpret(
                word,
                definition.angle,
                definition.length,
                definition.lengthScale);

            if (mesh == null)
            {
                mesh = new Mesh
                {
                    name = "L-System",
                    hideFlags = HideFlags.DontSave
                };
            }

            MeshBuilder.Build(mesh, lines);
            GetComponent<MeshFilter>().sharedMesh = mesh;

            timer.Stop();
            GenerationMilliseconds = timer.Elapsed.TotalMilliseconds;

            IterationsDone = iterationsDone;
            WordLength = word.Length;
            SegmentCount = lines.Count;

            Rebuilt?.Invoke();
        }

        private void OnDisable()
        {
            if (mesh == null)
                return;

            // Meshes are not garbage collected, so destroy explicitly.
            if (Application.isPlaying)
                Destroy(mesh);
            else
                DestroyImmediate(mesh);

            mesh = null;
        }

        /// <summary>Saves the current definition to StreamingAssets/LSystems.</summary>
        [ContextMenu("Save Definition To JSON")]
        private void SaveDefinitionToJson()
        {
            PresetFileIO.Save(definition, PresetFileIO.SafeFileName(definition.name));
        }

        /// <summary>Logs the local-to-world matrix M = T·R·S applied to a point and a direction.</summary>
        [ContextMenu("Log Local-To-World Matrix")]
        private void LogLocalToWorldMatrix()
        {
            Matrix4x4 m = transform.localToWorldMatrix;
            Vector3 point = m.MultiplyPoint3x4(new Vector3(0f, 2f, 0f));   // w = 1: translated
            Vector3 direction = m.MultiplyVector(new Vector3(0f, 1f, 0f)); // w = 0: not translated

            Debug.Log($"localToWorldMatrix M =\n{m}\n" +
                      $"M · (0, 2, 0, 1) = {point:F2}   (a point)\n" +
                      $"M · (0, 1, 0, 0) = {direction:F2}   (a direction)");
        }
    }
}
