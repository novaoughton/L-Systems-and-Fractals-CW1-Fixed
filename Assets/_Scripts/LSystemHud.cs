using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LSystems
{
    /// <summary>
    /// On-screen display: the current system, its parameters, measured and predicted
    /// counts, generation time and key help. H shows or hides it.
    /// </summary>
    public class LSystemHud : MonoBehaviour
    {
        [Tooltip("Found automatically if left empty")]
        public LSystemGenerator generator;

        [Tooltip("Optional: shows which preset key is active")]
        public LSystemHotkeys hotkeys;

        public bool visible = true;

        [Range(10, 32)] public int fontSize = 16;

        private string text = "";
        private GUIStyle style;

        private void Awake()
        {
            if (generator == null) generator = FindAnyObjectByType<LSystemGenerator>();
            if (hotkeys == null && generator != null) hotkeys = generator.GetComponent<LSystemHotkeys>();
        }

        private void OnEnable()
        {
            if (generator != null) generator.Rebuilt += Refresh;
        }

        private void OnDisable()
        {
            if (generator != null) generator.Rebuilt -= Refresh;
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
                visible = !visible;
        }

        // Rebuilds the text once per rebuild, not every frame.
        private void Refresh()
        {
            LSystemDefinition d = generator.Definition;
            if (d == null)
                return;

            Dictionary<char, string> productions = d.ToDictionary(logWarnings: false);

            // cₙ = Mⁿ·c₀ for the iterations actually done.
            long[] c = GrowthMatrix.Predict(d.axiom, productions, generator.IterationsDone, out char[] alphabet);
            long predictedLength = 0;
            foreach (long count in c) predictedLength += count;
            int f = System.Array.IndexOf(alphabet, 'F');
            long predictedSegments = f >= 0 ? c[f] : 0;

            bool matches = predictedLength == generator.WordLength && predictedSegments == generator.SegmentCount;

            var sb = new StringBuilder();
            string key = hotkeys != null && hotkeys.CurrentPreset >= 0 ? $"[key {(hotkeys.CurrentPreset + 1) % 10}] " : "";
            sb.AppendLine($"<b>{key}{d.name}</b>");
            if (!string.IsNullOrEmpty(d.source)) sb.AppendLine($"<i>{d.source}</i>");
            sb.AppendLine($"Axiom: {d.axiom}");
            foreach (var p in productions) sb.AppendLine($"  {p.Key} → {p.Value}");
            sb.AppendLine($"Iterations n = {generator.IterationsDone}" +
                          (generator.IterationsDone < d.iterations ? $" (asked for {d.iterations}: stopped by the length cap)" : ""));
            sb.AppendLine($"Angle δ = {d.angle:0.##}°   Length d = {d.length:0.###}   Branch scale s = {d.lengthScale:0.##}");
            sb.AppendLine($"Word length |μ| = {generator.WordLength:N0}   Segments = {generator.SegmentCount:N0}   " +
                          $"Vertices = {generator.VertexCount:N0} ({(generator.Uses32BitIndices ? "32" : "16")}-bit)");
            sb.AppendLine($"Growth matrix predicts |μ| = {predictedLength:N0}, segments = {predictedSegments:N0}: " +
                          (matches ? "matches" : "<color=red>does not match</color>"));
            sb.AppendLine($"Generated in {generator.GenerationMilliseconds:0.0} ms");
            sb.AppendLine();
            sb.AppendLine("Keys: 1–0 presets   , . iterations   ← → angle   ↑ ↓ length   [ ] branch scale   R reset   H hide");

            text = sb.ToString();
        }

        private void OnGUI()
        {
            if (!visible || string.IsNullOrEmpty(text))
                return;

            if (style == null || style.fontSize != fontSize)
            {
                style = new GUIStyle(GUI.skin.box)
                {
                    alignment = TextAnchor.UpperLeft,
                    fontSize = fontSize,
                    richText = true,
                    wordWrap = true,
                    padding = new RectOffset(10, 10, 8, 8)
                };
                style.normal.textColor = Color.white;
            }

            float width = Mathf.Min(Screen.width - 20, 46 * fontSize);
            float height = style.CalcHeight(new GUIContent(text), width);
            GUI.Box(new Rect(10, 10, width, height), text, style);
        }
    }
}
