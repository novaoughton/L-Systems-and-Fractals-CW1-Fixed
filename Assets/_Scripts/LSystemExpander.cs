using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace LSystems
{
    /// <summary>
    /// Parallel rewriting: μ₀ = ω, μₖ₊₁ = P(μₖ). Symbols without a production are copied
    /// unchanged (a → a). Growth is exponential, so the word length is capped.
    /// </summary>
    public static class LSystemExpander
    {
        /// <summary>Largest word allowed: 1,000,000 chars ≈ 2 MB.</summary>
        public const int DefaultMaxLength = 1_000_000;

        /// <summary>Expands a definition; <paramref name="iterationsDone"/> is less than requested if the cap was reached.</summary>
        public static string Expand(
            LSystemDefinition definition,
            out int iterationsDone,
            int maxLength = DefaultMaxLength)
        {
            return Expand(
                definition.axiom,
                definition.ToDictionary(),
                definition.iterations,
                out iterationsDone,
                maxLength);
        }

        /// <summary>Applies the productions to the axiom up to <paramref name="iterations"/> times.</summary>
        public static string Expand(
            string axiom,
            IReadOnlyDictionary<char, string> productions,
            int iterations,
            out int iterationsDone,
            int maxLength = DefaultMaxLength)
        {
            string word = axiom ?? string.Empty;          // μ₀ = ω
            iterationsDone = 0;

            if (productions == null || productions.Count == 0)
                return word;                              // μₙ = ω

            for (int k = 0; k < iterations; k++)
            {
                // Predict |μₖ₊₁| first, so an oversized word is never built.
                long nextLength = NextLength(word, productions);

                if (nextLength > maxLength)
                {
                    Debug.LogWarning(
                        $"L-system stopped after {iterationsDone} of {iterations} iterations: " +
                        $"the next word would be {nextLength:N0} symbols (limit {maxLength:N0}).");
                    break;
                }

                word = Rewrite(word, productions, (int)nextLength); // μₖ₊₁ = P(μₖ)
                iterationsDone++;
            }

            return word;
        }

        /// <summary>
        /// |μₖ₊₁| = Σ|χᵢ| without building the word (|χᵢ| = 1 for symbols with no production).
        /// A long, so the sum cannot overflow before it is compared with the cap.
        /// </summary>
        public static long NextLength(string word, IReadOnlyDictionary<char, string> productions)
        {
            long total = 0;

            foreach (char a in word)
                total += productions.TryGetValue(a, out string chi) ? chi.Length : 1;

            return total;
        }

        /// <summary>One rewriting step; <paramref name="capacity"/> is the exact result length.</summary>
        private static string Rewrite(string word, IReadOnlyDictionary<char, string> productions, int capacity)
        {
            var next = new StringBuilder(capacity);

            foreach (char a in word)
            {
                if (productions.TryGetValue(a, out string chi))
                    next.Append(chi);                     // a → χ
                else
                    next.Append(a);                       // a → a
            }

            return next.ToString();
        }
    }
}
