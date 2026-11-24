using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace LSystems
{
    /// <summary>Fills a mesh with line segments (line topology).</summary>
    public static class MeshBuilder
    {
        /// <summary>Most vertices a 16-bit index buffer can address: 2¹⁶ − 1.</summary>
        public const int MaxVertices16Bit = 65_535;

        /// <summary>Replaces the mesh's contents with one line per segment.</summary>
        public static void Build(Mesh mesh, IReadOnlyList<LineSegment> lines)
        {
            int segmentCount = lines.Count;

            // Segment i uses vertices 2i and 2i + 1.
            var vertices = new Vector3[2 * segmentCount];
            var indices = new int[2 * segmentCount];

            for (int i = 0; i < segmentCount; i++)
            {
                vertices[2 * i] = lines[i].Start;
                vertices[2 * i + 1] = lines[i].End;
                indices[2 * i] = 2 * i;
                indices[2 * i + 1] = 2 * i + 1;
            }

            mesh.Clear();

            // 32-bit indices only when needed; must be set before the vertices.
            mesh.indexFormat = vertices.Length > MaxVertices16Bit
                ? IndexFormat.UInt32
                : IndexFormat.UInt16;

            mesh.vertices = vertices;
            mesh.SetIndices(indices, MeshTopology.Lines, 0);
            mesh.RecalculateBounds();
        }
    }
}
