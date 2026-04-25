using System;
using System.Linq;
using System.Text;
using UnityEngine;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;

namespace HGO
{
    /// <summary>
    /// SecurePrefs
    /// ===========
    /// A wrapper around Unity `PlayerPrefs`.
    ///
    /// **ENCRYPTION DISABLED FOR DEBUGGING**
    /// </summary>
    public static class SecurePrefs
    {
        /*────────────────────────── High-level API ──────────────────────────*/

        #region String / Int / Float helpers

        public static void SetEncryptedString(string key, string value, bool autoSave = true)
        {
            // Direct save without encryption
            PlayerPrefs.SetString(key, value);
            if (autoSave) PlayerPrefs.Save();
        }

        public static string GetDecryptedString(string key, string defaultValue = "")
        {
            if (!PlayerPrefs.HasKey(key)) return defaultValue;
            // Direct load without decryption
            return PlayerPrefs.GetString(key, defaultValue);
        }

        public static void SetEncryptedInt(string key, int value, bool autoSave = true)
            => SetEncryptedString(key, value.ToString(), autoSave);

        public static int GetDecryptedInt(string key, int defaultValue = 0)
            => int.TryParse(GetDecryptedString(key, defaultValue.ToString()), out var v) ? v : defaultValue;

        public static void SetEncryptedFloat(string key, float value, bool autoSave = true)
            => SetEncryptedString(key, value.ToString("R"), autoSave);

        public static float GetDecryptedFloat(string key, float defaultValue = 0f) =>
            float.TryParse(GetDecryptedString(key, defaultValue.ToString("R")), out var v) ? v : defaultValue;

        public static void SetEncryptedObject<T>(string key, T obj, bool autoSave = true)
        {
            string json = JsonConvert.SerializeObject(obj);
            SetEncryptedString(key, json, autoSave);
        }

        public static T GetDecryptedObject<T>(string key, T defaultValue = default)
        {
            string json = GetDecryptedString(key);
            return string.IsNullOrEmpty(json) ? defaultValue : JsonConvert.DeserializeObject<T>(json);
        }

        #endregion

        #region Convenience (HasKey / DeleteKey)
        public static bool HasKey(string key) => PlayerPrefs.HasKey(key);

        public static void DeleteKey(string key, bool autoSave = true)
        {
            if (PlayerPrefs.HasKey(key))
            {
                PlayerPrefs.DeleteKey(key);
                if (autoSave) PlayerPrefs.Save();
            }
        }
        #endregion

        // ─────────── File Storage Settings ───────────
        private const string FileName = "secure_prefs.json";
        private static readonly string FilePath =
            Path.Combine(Application.persistentDataPath, FileName);
        private static Dictionary<string, string> _filePrefs;

        #region File-based API

        /// <summary>
        /// Loads the file-based preferences into memory (lazy).
        /// </summary>
        private static void LoadFilePrefs()
        {
            if (_filePrefs != null) return;
            try
            {
                if (File.Exists(FilePath))
                {
                    string text = File.ReadAllText(FilePath);
                    _filePrefs = JsonConvert.DeserializeObject<Dictionary<string, string>>(text)
                                 ?? new Dictionary<string, string>();
                }
                else
                {
                    _filePrefs = new Dictionary<string, string>();
                }
            }
            catch
            {
                _filePrefs = new Dictionary<string, string>();
            }
        }

        /// <summary>
        /// Persists the in-memory dictionary to disk as JSON.
        /// </summary>
        private static void SaveFilePrefs()
        {
            try
            {
                string json = JsonConvert.SerializeObject(_filePrefs, Formatting.Indented);
                File.WriteAllText(FilePath, json);
            }
            catch (Exception e)
            {
                Debug.LogError($"SecurePrefs: failed to save file prefs: {e}");
            }
        }

        /// <summary>
        /// Stores a string under the given key in the JSON file (Plain Text).
        /// </summary>
        public static void SetEncryptedStringToFile(string key, string value)
        {
            LoadFilePrefs();
            _filePrefs[key] = value;
            SaveFilePrefs();
        }
        
        public static void SetEncryptedIntToFile(string key, int value)
        {
            SetEncryptedStringToFile(key, value.ToString());
        }

        public static int GetDecryptedIntFromFile(string key, int defaultValue = 0)
        {
            string str = GetDecryptedStringFromFile(key, defaultValue.ToString());
            return int.TryParse(str, out var v) ? v : defaultValue;
        }

        public static void SetEncryptedFloatToFile(string key, float value)
        {
            SetEncryptedStringToFile(key, value.ToString("R"));
        }

        public static float GetDecryptedFloatFromFile(string key, float defaultValue = 0f)
        {
            string str = GetDecryptedStringFromFile(key, defaultValue.ToString("R"));
            return float.TryParse(str, out var v) ? v : defaultValue;
        }

        public static void SetEncryptedObjectToFile<T>(string key, T obj)
        {
            string json = JsonConvert.SerializeObject(obj);
            SetEncryptedStringToFile(key, json);
        }

        public static T GetDecryptedObjectFromFile<T>(string key, T defaultValue = default)
        {
            string json = GetDecryptedStringFromFile(key, null);
            if (string.IsNullOrEmpty(json))
                return defaultValue;
            try
            {
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// Retrieves a string from the JSON file store (Plain Text).
        /// </summary>
        public static string GetDecryptedStringFromFile(string key, string defaultValue = "")
        {
            LoadFilePrefs();
            if (!_filePrefs.TryGetValue(key, out var val))
                return defaultValue;
            return val;
        }

        public static bool HasKeyInFile(string key)
        {
            LoadFilePrefs();
            return _filePrefs.ContainsKey(key);
        }

        public static void DeleteKeyFromFile(string key)
        {
            LoadFilePrefs();
            if (_filePrefs.Remove(key))
                SaveFilePrefs();
        }

        public static void ClearFilePrefs()
        {
            _filePrefs = new Dictionary<string, string>();
            SaveFilePrefs();
        }

        #endregion

        // ─────────── Keys to clear for a fresh login ───────────

        public static void ClearSecurePrefsData()
        {
            PlayerSave.ClearAllPurchased();           
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}
