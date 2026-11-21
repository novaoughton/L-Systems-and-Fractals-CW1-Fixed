using UnityEngine;
using LSystems;
using System.Collections.Generic;

[ExecuteAlways]
public class TreeGenerator : MonoBehaviour
{
    [SerializeField] private string axiom = "FB";
    [SerializeField] private int iterations;
    [SerializeField] private float length;
    [SerializeField] private float angle;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private List<LineSegment> lineList =
        new List<LineSegment>();

    private void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void OnValidate()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        RebuildTree();
    }

    private void RebuildTree()
    {
        if (string.IsNullOrEmpty(axiom))
            axiom = "B";

        string tree = LSystemExpander.Expand(axiom, iterations);

        lineList = TurtleInterpreter.Interpret(
            tree,
            startPosition,
            startRotation,
            length,
            angle);

        MeshBuilder.Build(
            gameObject,
            lineList,
            transform);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.brown;

        foreach (LineSegment line in lineList)
            Gizmos.DrawLine(line.Start, line.End);
    }
}