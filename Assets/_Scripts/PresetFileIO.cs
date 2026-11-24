using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LSystems
{
    /// <summary>
    /// Reads and writes configuration files: one <see cref="LSystemDefinition"/> per JSON
    /// file in StreamingAssets/LSystems, which stays editable after a build.
    /// </summary>
    public static class PresetFileIO
    {
        public const string FolderName = "LSystems";

        public static string Folder => Path.Combine(Application.streamingAssetsPath, FolderName);

        /// <summary>Full path for a file name, adding ".json" if missing.</summary>
        public static string PathFor(string fileName)
        {
            if (!fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                fileName += ".json";
            return Path.Combine(Folder, fileName);
        }

        /// <summary>Loads a file; returns false with a warning if it is missing or invalid.</summary>
        public static bool TryLoad(string fileName, out LSystemDefinition definition)
        {
            definition = null;
            string path = PathFor(fileName);

            if (!File.Exists(path))
            {
                Debug.LogWarning($"Configuration file not found: {path}");
                return false;
            }

            try
            {
                definition = JsonUtility.FromJson<LSystemDefinition>(File.ReadAllText(path));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Could not read configuration file {fileName}: {e.Message}");
                return false;
            }

            if (definition == null)
            {
                Debug.LogWarning($"Configuration file {fileName} is empty.");
                return false;
            }

            return true;
        }

        /// <summary>Saves a definition as pretty-printed JSON.</summary>
        public static void Save(LSystemDefinition definition, string fileName)
        {
            Directory.CreateDirectory(Folder);
            string path = PathFor(fileName);
            File.WriteAllText(path, JsonUtility.ToJson(definition, prettyPrint: true));
            Debug.Log($"Saved L-system \"{definition.name}\" to {path}");
        }

        /// <summary>All configuration files, sorted by name.</summary>
        public static string[] ListFiles()
        {
            if (!Directory.Exists(Folder))
                return Array.Empty<string>();

            return Directory.GetFiles(Folder, "*.json")
                            .Select(Path.GetFileName)
                            .OrderBy(f => f, StringComparer.Ordinal)
                            .ToArray();
        }

        /// <summary>Makes a display name safe to use as a file name.</summary>
        public static string SafeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                name = "L-System";

            foreach (char c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');

            return name.Replace(' ', '_');
        }
    }
}
