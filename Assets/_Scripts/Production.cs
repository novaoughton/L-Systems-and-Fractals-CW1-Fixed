using System;
using UnityEngine;

namespace LSystems
{
    /// <summary>
    /// One production a → χ: every <c>predecessor</c> symbol is replaced by the
    /// <c>successor</c> word on each iteration, e.g. F → F[+F]F[-F]F.
    /// </summary>
    [Serializable]
    public struct Production
    {
        // A string, not a char: JsonUtility writes a char as a number ('F' becomes 70).
        [Tooltip("The single symbol to replace, e.g. F")]
        public string predecessor;

        // May be empty (a → ε), which deletes the symbol.
        [Tooltip("What the symbol is replaced with on every iteration, e.g. F[+F]F[-F]F")]
        public string successor;

        public Production(string predecessor, string successor)
        {
            this.predecessor = predecessor;
            this.successor = successor;
        }

        /// <summary>The predecessor as a char, or '\0' if it is empty.</summary>
        public char PredecessorChar =>
            string.IsNullOrEmpty(predecessor) ? '\0' : predecessor[0];

        /// <summary>True when there is exactly one predecessor symbol and a successor (which may be empty).</summary>
        public bool IsValid =>
            predecessor != null && predecessor.Length == 1 && successor != null;

        public override string ToString() => $"{predecessor} → {successor}";
    }
}
