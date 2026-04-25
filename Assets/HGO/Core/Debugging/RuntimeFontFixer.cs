using UnityEngine;
using TMPro;
using System.Collections;

namespace HGO.Core
{
    public class RuntimeFontFixer : MonoBehaviour
    {
        private void Start()
        {
            // Subscribe to language changes
            LanguageManager.LanguageManager.onLanguageChanged += FixCurrentFont;
            
            // Try to fix immediately (delayed to ensure LanguageManager is ready)
            StartCoroutine(FixSequence());
        }

        private void OnDestroy()
        {
            LanguageManager.LanguageManager.onLanguageChanged -= FixCurrentFont;
        }

        private IEnumerator FixSequence()
        {
            yield return null; // Wait 1 frame
            FixCurrentFont();
        }

        public void FixCurrentFont()
        {
            var manager = LanguageManager.LanguageManager.Instance;
            if (manager == null) return;

            string currentID = manager.GetCurrentLanguage();
            // Assuming Languages is public List<Language> based on analysis
            foreach (var lang in manager.Languages)
            {
                if (lang.LanguageID == currentID)
                {
                    CheckAndReload(lang);
                    break; 
                }
            }
        }

        private void CheckAndReload(LanguageManager.Language lang)
        {
            if (lang.fontAssetTextMesh != null)
            {
                // Check missing Atlas OR missing Material
                bool missingAtlas = lang.fontAssetTextMesh.atlasTexture == null;
                bool missingMat = false;
                
                // Safety check for material access which can throw exceptions if unassigned
                try {
                    if (lang.fontAssetTextMesh.material == null) missingMat = true;
                } catch { missingMat = true; }

                if (missingAtlas || missingMat)
                {
                    string reason = missingAtlas ? "MISSING ATLAS" : "MISSING MATERIAL";
                    Debug.LogWarning($"[RuntimeFontFixer] Issue detected: {reason} for '{lang.fontAssetTextMesh.name}'. Searching Resources...");

                    // Load ALL fonts in Resources to find a match by name (slower but reliable for deep paths)
                    TMP_FontAsset[] allFonts = Resources.LoadAll<TMP_FontAsset>("");
                    TMP_FontAsset newFont = null;
                    
                    foreach (var f in allFonts)
                    {
                        if (f.name == lang.fontAssetTextMesh.name)
                        {
                            newFont = f;
                            break;
                        }
                    }

                    if (newFont != null)
                    {
                        Debug.Log($"[RuntimeFontFixer] FOUND & REPLACED! '{lang.fontAssetTextMesh.name}' (Mat: {newFont.material != null})");
                        lang.fontAssetTextMesh = newFont;
                    }
                    else
                    {
                        Debug.LogError($"[RuntimeFontFixer] FAILED. Could not find '{lang.fontAssetTextMesh.name}' anywhere in Resources.");
                    }
                }
                else
                {
                    Debug.Log($"[RuntimeFontFixer] Font '{lang.fontAssetTextMesh.name}' checks out OK (Atlas & Mat Present).");
                }
            }
        }
    }
}
