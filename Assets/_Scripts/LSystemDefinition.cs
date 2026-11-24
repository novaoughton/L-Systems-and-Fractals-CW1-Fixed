using System;
using System.Collections.Generic;
using UnityEngine;

namespace LSystems
{
    /// <summary>
    /// One L-system: the grammar G = ⟨V, ω, P⟩ (V is implied by ω and P), the number of
    /// iterations and the turtle settings. Shared by the Inspector, the JSON files and the hotkeys.
    /// </summary>
    [Serializable]
    public class LSystemDefinition
    {
        [Tooltip("Display name, e.g. \"Brief (a) - ABOP Fig 1.24a\"")]
        public string name = "New L-System";

        [Header("Grammar  G = <V, ω, P>")]
        [Tooltip("ω: the starting word")]
        public string axiom = "F";

        [Tooltip("P: the productions. Each one replaces a symbol with a word on every iteration. One per symbol.")]
        public List<Production> productions = new List<Production>
        {
            new Production("F", "F[+F]F[-F]F")
        };

        [Header("Derivation")]
        [Tooltip("n: how many times the productions are applied to the axiom")]
        [Range(0, 10)]
        public int iterations = 4;

        [Header("Turtle interpretation")]
        [Tooltip("δ: the angle in degrees turned by + and -")]
        public float angle = 25.7f;

        [Tooltip("d: the distance moved by F and f")]
        [Min(0f)]
        public float length = 1f;

        [Tooltip("Each branch ([) multiplies d by this. 1 = no change (ABOP default)")]
        [Range(0.1f, 1.5f)]
        public float lengthScale = 1f;

        [Header("Reference")]
        [Tooltip("Where this system comes from, for the report bibliography")]
        [TextArea]
        public string source = "";

        /// <summary>
        /// The productions as a lookup table a → χ (O(1) per symbol). Invalid entries are
        /// skipped; for a duplicate predecessor the first is kept and a warning is logged.
        /// </summary>
        /// <param name="logWarnings">False when only reading the table, so warnings are not repeated.</param>
        public Dictionary<char, string> ToDictionary(bool logWarnings = true)
        {
            var table = new Dictionary<char, string>();

            if (productions == null)
                return table;

            foreach (Production production in productions)
            {
                if (!production.IsValid)
                    continue;

                if (!table.TryAdd(production.PredecessorChar, production.successor) && logWarnings)
                {
                    Debug.LogWarning(
                        $"[{name}] More than one production for '{production.PredecessorChar}'. " +
                        $"Keeping \"{table[production.PredecessorChar]}\", ignoring \"{production.successor}\".");
                }
            }

            return table;
        }

        /// <summary>An independent copy, so edits never change the saved preset.</summary>
        public LSystemDefinition Clone()
        {
            return new LSystemDefinition
            {
                name = name,
                axiom = axiom,
                productions = productions == null ? new List<Production>() : new List<Production>(productions), // Production is a struct, so elements are copied
                iterations = iterations,
                angle = angle,
                length = length,
                lengthScale = lengthScale,
                source = source
            };
        }
    }
}
