using System.Collections.Generic;
using UnityEngine;

namespace LSystems
{
    public static class MeshBuilder
    {
        public static void Build(
            GameObject gameObject,
            IReadOnlyList<LineSegment> lines,
            Transform root)
        {
            MeshFilter filter = gameObject.GetComponent<MeshFilter>();
            if (filter == null)
                filter = gameObject.AddComponent<MeshFilter>();

            MeshRenderer renderer =
                gameObject.GetComponent<MeshRenderer>();
            if (renderer == null)
                renderer = gameObject.AddComponent<MeshRenderer>();

            var vertices = new List<Vector3>();
            var indices = new List<int>();

            foreach (LineSegment line in lines)
            {
                int index = vertices.Count;
                vertices.Add(root.InverseTransformPoint(line.Start));
                vertices.Add(root.InverseTransformPoint(line.End));
                indices.Add(index);
                indices.Add(index + 1);
            }

            Mesh mesh = filter.sharedMesh;

            if (mesh == null)
            {
                mesh = new Mesh
                {
                    name = "Generated Tree"
                };

                filter.sharedMesh = mesh;
            }

            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetIndices(indices, MeshTopology.Lines, 0);
            mesh.RecalculateBounds();
        }
    }
}