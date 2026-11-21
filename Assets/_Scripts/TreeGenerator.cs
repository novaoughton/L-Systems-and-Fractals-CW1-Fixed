using UnityEngine;
using LSystems;
using System.Collections.Generic;

[ExecuteAlways]
public class TreeGenerator : MonoBehaviour
{
    private string tree;
    [SerializeField] private string axiom = "FB";
    [SerializeField] private int iterations;
    Stack<PushPopHelper> stack = new Stack<PushPopHelper>();
    private PushPopHelper helper;
    [SerializeField] private float length;
    [SerializeField] private float angle;
    private List<List<Vector3>> LineList = new List<List<Vector3>>();
    private Vector3 startPosition;
    private Quaternion startRotation;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;



    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        RebuildTree();
    }



    void OnDrawGizmos()
    {
        Gizmos.color = Color.brown;
        foreach (List<Vector3> line in LineList)
        {
            Gizmos.DrawLine(line[0], line[1]);
        }
    }

    // {BUGS} --- Rebuilds the tree if a value changes in the inspector.
    void OnValidate()
    {
        RebuildTree();
    }

    void RebuildTree()
    {
        if (string.IsNullOrEmpty(axiom))
        {
            axiom = "B";
        }

        transform.position = startPosition;
        transform.rotation = startRotation;
        stack.Clear();

        tree = axiom;
        ExpandTreeString();
        CreateMesh();
    }



    // {BUGS} --- Ensures that the GameObject has a MeshFilter and MeshRenderer component, and assigns a default material if none is present.
    void EnsureMeshComponents()
    {
        meshFilter = GetComponent<MeshFilter>();
        if (meshFilter == null)
        {
            meshFilter = gameObject.AddComponent<MeshFilter>();
        }

        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer == null)
        {
            meshRenderer = gameObject.AddComponent<MeshRenderer>();
        }

        if (meshRenderer.sharedMaterial == null)
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                shader = Shader.Find("Unlit/Color");
            }
            meshRenderer.sharedMaterial = shader != null ? new Material(shader) : null;
        }
    }



    // {STEP 1} --- First, the algorithm to expand the sentence
    void ExpandTreeString()
    {
        string expandedTree;

        for (int i = 0; i < iterations; i++)
        {
            expandedTree = "";
            foreach (char j in tree)
            {
                expandedTree += j switch
                {
                    'F' => "FF",
                    'B' => "[lFB][rFB]",
                    _ => j.ToString()
                };
            }
            tree = expandedTree;
            Debug.Log("Tree at iteration " + i + " is " + tree);
        };
    }



    // {STEP 2} --- Then, the algorithm to drive the turtle and create mesh lines
    void CreateMesh()
    {
        EnsureMeshComponents();
        LineList.Clear(); // Ensure working from a clean slate each time the mesh is created
        Vector3 initialPosition = transform.position;
        foreach (char j in tree)
        {
            switch (j)
            {
                case 'F':
                    initialPosition = transform.position;
                    transform.Translate(translation: Vector3.up * length);
                    LineList.Add(new List<Vector3>() {initialPosition, transform.position});
                    initialPosition = transform.position;
                    break;
                case 'B':
                    // DO NOTHING
                    break;
                case '[':
                    stack.Push(new PushPopHelper()
                    {
                        position = transform.position,
                        rotation = transform.rotation
                    });
                    break;
                case ']':
                    PushPopHelper helper = stack.Pop();
                    transform.position = helper.position;
                    transform.rotation = helper.rotation;
                    break;
                case 'l':
                    transform.Rotate(Vector3.back, angle);
                    break;
                case 'r':
                    transform.Rotate(Vector3.forward, angle);
                    break;
            }
        }

        transform.position = startPosition;
        transform.rotation = startRotation;

        List<Vector3> vertices = new List<Vector3>();
        List<int> indices = new List<int>();

        foreach (List<Vector3> line in LineList)
        {
            int startIndex = vertices.Count;
            vertices.Add(transform.InverseTransformPoint(line[0]));
            vertices.Add(transform.InverseTransformPoint(line[1]));
            indices.Add(startIndex);
            indices.Add(startIndex + 1);
        }

        Mesh mesh = meshFilter.sharedMesh;
        if (mesh == null)
        {
            mesh = new Mesh();
            mesh.name = "Generated Tree";
            meshFilter.sharedMesh = mesh;
        }

        mesh.Clear();
        mesh.SetVertices(vertices);
        mesh.SetIndices(indices, MeshTopology.Lines, 0);
        mesh.RecalculateBounds();
    }
}
