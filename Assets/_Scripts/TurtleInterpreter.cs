using System.Collections.Generic;
using UnityEngine;

namespace LSystems
{
    /// <summary>One line drawn by the turtle, in local space.</summary>
    public struct LineSegment
    {
        public Vector3 Start;
        public Vector3 End;
    }

    /// <summary>
    /// Reads a word as turtle commands: F draw, f move, + left, - right, | turn around,
    /// [ push, ] pop. Other symbols are ignored.
    /// </summary>
    public static class TurtleInterpreter
    {
        /// <summary>Draws the word from S₀ and returns every segment in drawing order.</summary>
        /// <param name="angle">δ in degrees.</param>
        /// <param name="length">d, the step length.</param>
        /// <param name="lengthScale">s: d is multiplied by this at every [.</param>
        public static List<LineSegment> Interpret(
            string word,
            float angle,
            float length,
            float lengthScale = 1f)
        {
            var lines = new List<LineSegment>(CountDrawCommands(word));
            var stack = new Stack<TurtleState>();
            TurtleState state = TurtleState.Initial(length);   // S₀

            // Rotations about Z, built once.
            Quaternion turnLeft = Quaternion.AngleAxis(angle, Vector3.forward);
            Quaternion turnRight = Quaternion.AngleAxis(-angle, Vector3.forward);
            Quaternion turnAround = Quaternion.AngleAxis(180f, Vector3.forward);

            int unmatchedPops = 0;

            foreach (char command in word)
            {
                switch (command)
                {
                    case 'F':                                   // pᵢ = pᵢ₋₁ + dĥ, draw
                        Vector3 next = state.position + state.Heading * state.length;
                        lines.Add(new LineSegment { Start = state.position, End = next });
                        state.position = next;
                        break;

                    case 'f':                                   // pᵢ = pᵢ₋₁ + dĥ, no line
                        state.position += state.Heading * state.length;
                        break;

                    case '+':                                   // α + δ
                        state.rotation *= turnLeft;
                        break;

                    case '-':                                   // α − δ
                        state.rotation *= turnRight;
                        break;

                    case '|':                                   // α + 180°
                        state.rotation *= turnAround;
                        break;

                    case '[':
                        stack.Push(state);
                        state.length *= lengthScale;            // d·s
                        break;

                    case ']':
                        if (stack.Count > 0)
                            state = stack.Pop();
                        else
                            unmatchedPops++;
                        break;
                }
            }

            if (unmatchedPops > 0)
            {
                Debug.LogWarning(
                    $"The word has {unmatchedPops} more ']' than '[', so those were ignored. " +
                    "Check that the brackets in the productions match.");
            }

            return lines;
        }

        /// <summary>The number of F commands, i.e. segments drawn.</summary>
        public static int CountDrawCommands(string word)
        {
            int count = 0;

            foreach (char command in word)
                if (command == 'F')
                    count++;

            return count;
        }
    }
}
