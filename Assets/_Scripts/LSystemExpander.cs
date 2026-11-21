using System.Text;

namespace LSystems
{
    public static class LSystemExpander
    {
        public static string Expand(string axiom, int iterations)
        {
            string tree = axiom;

            for (int i = 0; i < iterations; i++)
            {
                var expanded = new StringBuilder();

                foreach (char symbol in tree)
                {
                    expanded.Append(symbol switch
                    {
                        'F' => "FF",
                        'B' => "[lFB][rFB]",
                        _ => symbol.ToString()
                    });
                }

                tree = expanded.ToString();
            }

            return tree;
        }
    }
}