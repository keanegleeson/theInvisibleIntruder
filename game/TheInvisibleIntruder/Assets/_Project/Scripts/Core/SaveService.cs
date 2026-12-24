using System;
using System.IO;
using UnityEngine;

namespace TheInvisibleIntruder.Core
{
    /// <summary>
    /// Small JSON save service. Autosave is one slot for now; manual slots can use the same API.
    /// </summary>
    public static class SaveService
    {
        public const string AutosaveSlot = "autosave";

        public static string SaveDirectory
        {
            get { return Path.Combine(Application.persistentDataPath, "saves"); }
        }

        public static string SlotPath(string slot)
        {
            return Path.Combine(SaveDirectory, (string.IsNullOrEmpty(slot) ? AutosaveSlot : slot) + ".json");
        }

        public static bool HasSave(string slot = AutosaveSlot)
        {
            string path = SlotPath(slot);
            return File.Exists(path) && new FileInfo(path).Length > 0;
        }

        public static bool Save(GameState state, string slot = AutosaveSlot)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            try
            {
                Directory.CreateDirectory(SaveDirectory);
                state.savedAtUtc = DateTime.UtcNow.ToString("o");
                string path = SlotPath(slot);
                string tempPath = path + ".tmp";
                string json = JsonUtility.ToJson(state, true);
                File.WriteAllText(tempPath, json);
                File.Copy(tempPath, path, true);
                File.Delete(tempPath);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[SaveService] Save failed: " + exception.Message);
                return false;
            }
        }

        public static GameState Load(string slot = AutosaveSlot)
        {
            string path = SlotPath(slot);
            if (!File.Exists(path))
            {
                return null;
            }

            try
            {
                string json = File.ReadAllText(path);
                GameState state = JsonUtility.FromJson<GameState>(json);
                return Normalize(state);
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[SaveService] Load failed: " + exception.Message);
                return null;
            }
        }

        public static void Delete(string slot = AutosaveSlot)
        {
            try
            {
                string path = SlotPath(slot);
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[SaveService] Delete failed: " + exception.Message);
            }
        }

        /// <summary>Repairs missing collections/arrays after loading old or partial saves.</summary>
        public static GameState Normalize(GameState state)
        {
            if (state == null)
            {
                state = new GameState();
            }

            if (state.schemaVersion <= 0)
            {
                state.schemaVersion = 1;
            }

            state.flags = state.flags ?? new System.Collections.Generic.List<string>();
            state.evidenceIds = state.evidenceIds ?? new System.Collections.Generic.List<string>();
            state.fieldNoteIds = state.fieldNoteIds ?? new System.Collections.Generic.List<string>();
            state.kitchenNoteIds = state.kitchenNoteIds ?? new System.Collections.Generic.List<string>();

            if (state.windowPlacement == null || state.windowPlacement.Length != 4)
            {
                state.windowPlacement = new[] { -1, -1, -1, -1 };
            }

            if (state.watchPosts == null || state.watchPosts.Length != 4)
            {
                state.watchPosts = new[] { "", "", "", "" };
            }

            if (state.watchHours == null || state.watchHours.Length != 4)
            {
                state.watchHours = new[] { 0, 0, 0, 0 };
            }

            return state;
        }
    }
}
