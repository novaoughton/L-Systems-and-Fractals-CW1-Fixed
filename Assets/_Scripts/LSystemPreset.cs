using UnityEngine;

namespace LSystems
{
    /// <summary>
    /// An L-system stored as an asset (Create → L-System → Preset), with context-menu
    /// commands to save it to or load it from a JSON configuration file.
    /// </summary>
    [CreateAssetMenu(menuName = "L-System/Preset", fileName = "New L-System Preset")]
    public class LSystemPreset : ScriptableObject
    {
        [Tooltip("Configuration file in StreamingAssets/LSystems, e.g. 01_BriefA.json")]
        public string fileName = "New_L-System.json";

        public LSystemDefinition definition = new LSystemDefinition();

        [ContextMenu("Save to JSON")]
        private void SaveToJson() => PresetFileIO.Save(definition, fileName);

        [ContextMenu("Load from JSON")]
        private void LoadFromJson()
        {
            if (!PresetFileIO.TryLoad(fileName, out LSystemDefinition loaded))
                return;

            definition = loaded;
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
    }
}
