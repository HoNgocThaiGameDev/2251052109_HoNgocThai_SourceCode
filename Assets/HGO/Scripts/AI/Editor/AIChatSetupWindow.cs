#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using HGO.AI;

namespace HGO.EditorScripts
{
    public class AIChatSetupWindow : EditorWindow
    {
        [MenuItem("Tools/HGO/Setup AI Chat Assistant")]
        public static void ShowWindow()
        {
            GetWindow<AIChatSetupWindow>("Setup AI Chat Assistant");
        }

        private GameObject globalChatPrefab;
        private GameObject mainMenuPrefab;

        private void OnGUI()
        {
            GUILayout.Label("AI Chat Integration Setup", EditorStyles.boldLabel);

            globalChatPrefab = (GameObject)EditorGUILayout.ObjectField("Global Chat Prefab", globalChatPrefab, typeof(GameObject), false);
            mainMenuPrefab = (GameObject)EditorGUILayout.ObjectField("Main Menu Prefab", mainMenuPrefab, typeof(GameObject), false);

            if (GUILayout.Button("1. Generate AI Chat Prefab"))
            {
                if (globalChatPrefab != null)
                {
                    GenerateAIPrefab();
                }
                else
                {
                    Debug.LogError("Please assign the GlobalChatManager prefab first!");
                }
            }

            if (GUILayout.Button("2. Add Button to Main Menu"))
            {
                if (mainMenuPrefab != null)
                {
                    AddButtonToMainMenu();
                }
                else
                {
                    Debug.LogError("Please assign the Main Menu prefab first!");
                }
            }
        }

        private void GenerateAIPrefab()
        {
            string path = AssetDatabase.GetAssetPath(globalChatPrefab);
            string newPath = path.Replace("GlobalChatManager", "AIChatAssistant");

            if (!AssetDatabase.CopyAsset(path, newPath))
            {
                Debug.LogError("Failed to copy prefab!");
                return;
            }

            AssetDatabase.Refresh();

            GameObject newPrefab = PrefabUtility.LoadPrefabContents(newPath);
            GlobalChatManager oldManager = newPrefab.GetComponent<GlobalChatManager>();
            
            AIChatManager aiManager = newPrefab.AddComponent<AIChatManager>();
            
            if (oldManager != null)
            {
                // Copy references
                aiManager.UIChat = oldManager.UIChat;
                aiManager.botChatEntryPrefab = oldManager.chatEntryPrefab;
                aiManager.playerChatEntryPrefab = oldManager.playerChatEntryPrefab;
                aiManager.chatContainer = oldManager.chatContainer;
                aiManager.errorMessage = oldManager.errorMessage;
                aiManager.messageInputField = oldManager.messageInputField;
                aiManager.scrollRect = oldManager.scrollRect;
                aiManager.sendButton = oldManager.sendButton;
                
                // Automatically find and remove MiniChatContainer
                Transform miniChatContainer = newPrefab.transform.Find("MiniChatContainer");
                if (miniChatContainer != null)
                {
                    DestroyImmediate(miniChatContainer.gameObject, true);
                    Debug.Log("Auto-removed MiniChatContainer from AI Chat Prefab.");
                }

                DestroyImmediate(oldManager, true);
            }

            PrefabUtility.SaveAsPrefabAsset(newPrefab, newPath);
            PrefabUtility.UnloadPrefabContents(newPrefab);

            Debug.Log("Successfully created AIChatAssistant prefab at: " + newPath);
        }

        private void AddButtonToMainMenu()
        {
            // Just a helper log since modifying UI prefabs requires manual layout most times.
            Debug.Log("Please manually add a button to your Main Menu UI and link it to Instantiate / OpenUIChat() on your AIChatManager.");
            EditorUtility.DisplayDialog("Manual Step Required", "Due to complex UI layouts, please add the 'AI Chat' button manually to the Main Menu and call AIChatManager.OpenUIChat() on click.", "OK");
        }
    }
}
#endif
