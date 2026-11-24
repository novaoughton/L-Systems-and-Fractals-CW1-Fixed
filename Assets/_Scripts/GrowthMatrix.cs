using System.Collections.Generic;
using System.Linq;

namespace LSystems
{
    /// <summary>
    /// Predicts symbol counts without building the word: M[i, j] is the number of symbol i
    /// in the successor of symbol j, and cₙ = Mⁿ·c₀ (Rozenberg and Salomaa, 1980).
    /// </summary>
    public static class GrowthMatrix
    {
        /// <summary>Every symbol in the axiom and productions, sorted.</summary>
        public static char[] Alphabet(string axiom, IReadOnlyDictionary<char, string> productions)
        {
            var symbols = new SortedSet<char>(axiom ?? string.Empty);
            foreach (var p in productions)
            {
                symbols.Add(p.Key);
                symbols.UnionWith(p.Value);
            }
            return symbols.ToArray();
        }

        /// <summary>The growth matrix M (identity column for symbols without a production).</summary>
        public static long[,] Build(char[] alphabet, IReadOnlyDictionary<char, string> productions)
        {
            int k = alphabet.Length;
            var m = new long[k, k];

            for (int j = 0; j < k; j++)
            {
                string chi = productions.TryGetValue(alphabet[j], out string s) ? s : alphabet[j].ToString();
                foreach (char c in chi)
                    m[System.Array.IndexOf(alphabet, c), j]++;
            }
            return m;
        }

        /// <summary>c: how many of each symbol a word contains.</summary>
        public static long[] Count(string word, char[] alphabet)
        {
            var c = new long[alphabet.Length];
            foreach (char a in word)
            {
                int i = System.Array.IndexOf(alphabet, a);
                if (i >= 0) c[i]++;
            }
            return c;
        }

        /// <summary>c' = M·c.</summary>
        public static long[] Multiply(long[,] m, long[] c)
        {
            int k = c.Length;
            var result = new long[k];
            for (int i = 0; i < k; i++)
                for (int j = 0; j < k; j++)
                    result[i] += m[i, j] * c[j];
            return result;
        }

        /// <summary>cₙ = Mⁿ·c₀, in O(n·k²) for k symbols.</summary>
        public static long[] Predict(string axiom, IReadOnlyDictionary<char, string> productions, int n, out char[] alphabet)
        {
            alphabet = Alphabet(axiom, productions);
            long[,] m = Build(alphabet, productions);
            long[] c = Count(axiom ?? string.Empty, alphabet);

            for (int step = 0; step < n; step++)
                c = Multiply(m, c);

            return c;
        }
    }
}
