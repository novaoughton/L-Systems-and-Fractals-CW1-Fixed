using UnityEngine;
using UnityEngine.InputSystem;

namespace LSystems
{
    /// <summary>
    /// Play-mode keys: 1–9, 0 load files; . , iterations; ← → angle; ↑ ↓ length;
    /// ] [ branch scale; R reset. Edits a copy, so the files never change.
    /// </summary>
    [RequireComponent(typeof(LSystemGenerator))]
    public class LSystemHotkeys : MonoBehaviour
    {
        [Tooltip("Configuration files in StreamingAssets/LSystems, loaded by keys 1–9 then 0, in this order")]
        public string[] presetFiles =
        {
            "01_BriefA_ABOP_Fig1-24a.json",
            "02_BriefB_ABOP_Fig1-24b.json",
            "03_BriefC_ABOP_Fig1-24c.json",
            "04_BriefD_ABOP_Fig1-24d.json",
            "05_BriefE_ABOP_Fig1-24e.json",
            "06_BriefF_ABOP_Fig1-24f.json",
            "07_IslandsAndLakes_ABOP_Fig1-8.json",
            "08_KochCurve_ABOP_Fig1-9a.json",
            "09_DragonCurve_Bourke.json",
            "10_HilbertCurve_Bourke.json",
        };

        [Tooltip("Load the first file when Play mode starts")]
        public bool loadFirstPresetOnStart = true;

        [Header("Steps")]
        [Tooltip("Degrees added to or taken from the turning angle per key press")]
        public float angleStep = 2.5f;

        [Tooltip("The step length is multiplied or divided by this per key press")]
        [Min(1.01f)] public float lengthFactor = 1.1f;

        [Tooltip("Added to or taken from the branch length scale per key press")]
        public float lengthScaleStep = 0.05f;

        [Tooltip("Highest number of iterations the keys will request (the length cap still applies)")]
        public int maxIterations = 20;

        /// <summary>Index of the loaded file, or -1.</summary>
        public int CurrentPreset { get; private set; } = -1;

        private LSystemGenerator generator;
        private LSystemDefinition loaded;   // kept for Reset

        private static readonly Key[] DigitKeys =
            { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9, Key.Digit0 };
        private static readonly Key[] NumpadKeys =
            { Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4, Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9, Key.Numpad0 };

        private void Awake() => generator = GetComponent<LSystemGenerator>();

        private void Start()
        {
            int missing = 0;
            foreach (string file in presetFiles)
            {
                if (!System.IO.File.Exists(PresetFileIO.PathFor(file)))
                {
                    Debug.LogWarning($"L-system hotkeys: configuration file not found: {file}. " +
                                     "If you changed the file list, right-click this component and choose Reset.");
                    missing++;
                }
            }

            Debug.Log($"L-system hotkeys ready: {presetFiles.Length - missing} of {presetFiles.Length} configuration files found. " +
                      "Click inside the Game view, then press 1–9 or 0 (top row or numpad).");

            if (Keyboard.current == null)
                Debug.LogWarning("L-system hotkeys: no keyboard detected by the Input System.");

            if (loadFirstPresetOnStart && presetFiles.Length > 0)
                LoadPreset(0);
        }

        /// <summary>Loads configuration file <paramref name="index"/> and draws a copy of it.</summary>
        public void LoadPreset(int index)
        {
            if (index < 0 || index >= presetFiles.Length)
                return;

            if (!PresetFileIO.TryLoad(presetFiles[index], out LSystemDefinition definition))
                return;

            loaded = definition;
            CurrentPreset = index;
            generator.Definition = definition.Clone();
            Debug.Log($"Key {(index + 1) % 10}: loaded \"{definition.name}\" from {presetFiles[index]}");
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null)
                return;

            for (int i = 0; i < DigitKeys.Length && i < presetFiles.Length; i++)
            {
                if (kb[DigitKeys[i]].wasPressedThisFrame || kb[NumpadKeys[i]].wasPressedThisFrame)
                {
                    LoadPreset(i);
                    return;
                }
            }

            if (kb.rKey.wasPressedThisFrame && loaded != null)
            {
                generator.Definition = loaded.Clone();
                return;
            }

            LSystemDefinition d = generator.Definition;
            if (d == null)
                return;

            bool changed = false;

            // n ± 1
            if (kb.periodKey.wasPressedThisFrame) { d.iterations = Mathf.Min(d.iterations + 1, maxIterations); changed = true; }
            if (kb.commaKey.wasPressedThisFrame) { d.iterations = Mathf.Max(d.iterations - 1, 0); changed = true; }

            // δ ± step
            if (kb.rightArrowKey.wasPressedThisFrame) { d.angle += angleStep; changed = true; }
            if (kb.leftArrowKey.wasPressedThisFrame) { d.angle -= angleStep; changed = true; }

            // d × or ÷ factor: never reaches 0, and up then down returns exactly
            if (kb.upArrowKey.wasPressedThisFrame) { d.length *= lengthFactor; changed = true; }
            if (kb.downArrowKey.wasPressedThisFrame) { d.length /= lengthFactor; changed = true; }

            // s ± step, clamped to the Inspector's range
            if (kb.rightBracketKey.wasPressedThisFrame) { d.lengthScale = Mathf.Clamp(d.lengthScale + lengthScaleStep, 0.1f, 1.5f); changed = true; }
            if (kb.leftBracketKey.wasPressedThisFrame) { d.lengthScale = Mathf.Clamp(d.lengthScale - lengthScaleStep, 0.1f, 1.5f); changed = true; }

            if (changed)
                generator.MarkDirty();
        }
    }
}
