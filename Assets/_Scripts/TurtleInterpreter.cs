using System.Collections.Generic;
using UnityEngine;

namespace LSystems
{
    public struct LineSegment
    {
        public Vector3 Start;
        public Vector3 End;
    }

    public static class TurtleInterpreter
    {
        public static List<LineSegment> Interpret(
            string tree,
            Vector3 startPosition,
            Quaternion startRotation,
            float length,
            float angle)
        {
            var lines = new List<LineSegment>();
            var stack = new Stack<PushPopHelper>();
            var position = startPosition;
            var rotation = startRotation;

            foreach (char symbol in tree)
            {
                switch (symbol)
                {
                    case 'F':
                        Vector3 nextPosition =
                            position + rotation * (Vector3.up * length);

                        lines.Add(new LineSegment
                        {
                            Start = position,
                            End = nextPosition
                        });

                        position = nextPosition;
                        break;

                    case '[':
                        stack.Push(new PushPopHelper
                        {
                            position = position,
                            rotation = rotation
                        });
                        break;

                    case ']':
                        if (stack.Count > 0)
                        {
                            PushPopHelper saved = stack.Pop();
                            position = saved.position;
                            rotation = saved.rotation;
                        }
                        break;

                    case 'l':
                        rotation *= Quaternion.Euler(0f, 0f, angle);
                        break;

                    case 'r':
                        rotation *= Quaternion.Euler(0f, 0f, -angle);
                        break;
                }
            }

            return lines;
        }
    }
}