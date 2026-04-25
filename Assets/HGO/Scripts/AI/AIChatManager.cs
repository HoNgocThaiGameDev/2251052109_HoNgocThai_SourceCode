using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;
using System.Text;
using System.Linq;

namespace HGO.AI
{
    [Serializable]
    public class GradioRequest
    {
        public string[] data;
    }

    [Serializable]
    public class GradioResponse
    {
        public string[] data;
        public bool is_generating;
        public double duration;
        public double average_duration;
    }

    /// <summary>
    /// Manages the AI Chatbot interaction using Gradio's REST API endpoint.
    /// </summary>
    public class AIChatManager : MonoBehaviour
    {
        [Header("UI Elements")]
        public GameObject UIChat;                     // UI GameObject for the AI chat
        public ChatEntry botChatEntryPrefab;          // Prefab for Bot's messages (can reuse chatEntryPrefab)
        public ChatEntry playerChatEntryPrefab;       // Prefab for player's own messages
        public Transform chatContainer;               // Container for chat entries
        public TextMeshProUGUI errorMessage;          // Text component to display error messages
        public TMP_InputField messageInputField;      // Input field for typing messages
        public ScrollRect scrollRect;                 // ScrollRect component for the chat
        public Button sendButton;                     // Button to send messages
        public Button closeButton;                    // Button to close the chat UI
        
        [Header("API Settings")]
        [Tooltip("The Gradio API endpoint, e.g., https://thaihn11-hypergunner-qa-bot.hf.space/run/chat_response or /api/predict")]
        public string apiUrl = "https://thaihn11-hypergunner-qa-bot.hf.space/api/predict";

        [Header("Icons & Display")]
        public Sprite botIcon;
        public Sprite botFrame;
        public string botName = "AI Assistant";

        [Header("Message Settings")]
        public int messageCharacterLimit = 500;
        private bool isSending = false;

        private void Awake()
        {
            if (UIChat != null) UIChat.SetActive(false);
        }

        private void Start()
        {
            if (sendButton != null) sendButton.onClick.AddListener(SendMessageToBot);
            if (closeButton != null) closeButton.onClick.AddListener(CloseUIChat);
        }

        public void OpenUIChat()
        {
            if (UIChat != null)
            {
                UIChat.SetActive(true);
                // Optional: add a welcome message from the bot if the chat is empty
                if (chatContainer.childCount == 0)
                {
                    AddMessageToUI(botName, "Hi! I am the AI Assistant. How can I help you regarding Hyper Gunner Online?", false);
                }
            }
        }

        public void CloseUIChat()
        {
            if (UIChat != null) UIChat.SetActive(false);
        }

        public void SendMessageToBot()
        {
            if (isSending) return;

            string messageText = messageInputField.text.Trim();

            if (string.IsNullOrEmpty(messageText))
            {
                ShowErrorMessage("Message cannot be empty.");
                return;
            }

            if (messageText.Length > messageCharacterLimit)
            {
                ShowErrorMessage($"Message exceeds {messageCharacterLimit} characters.");
                return;
            }

            // Display player's message
            AddMessageToUI(PlayerSave.GetPlayerName(), messageText, true);
            messageInputField.text = string.Empty;

            // Send to API
            SendRequestAsync(messageText).Forget();
        }

        [Serializable]
        private class GradioEventRes
        {
            public string event_id;
        }

        [Serializable]
        private class GradioResponse
        {
            public string[] data;
        }

        private async UniTaskVoid SendRequestAsync(string userMessage)
        {
            isSending = true;

            // Format the base URL correctly for Gradio 4+
            string baseUrl = apiUrl.Trim();
            
            // Auto correct typical HuggingFace Gradio Space URLs to the SSE queue endpoint:
            if (baseUrl.Contains(".hf.space"))
            {
                // Extract just the host part
                Uri uri = new Uri(baseUrl);
                baseUrl = $"{uri.Scheme}://{uri.Host}/gradio_api/call/chat";
            }

            Debug.Log("AI Chat connecting to: " + baseUrl);

            // Escape quotes in user message and wrap in data array for ChatInterface
            string escapedMsg = userMessage.Replace("\"", "\\\"");
            string jsonBody = "{\"data\":[\"" + escapedMsg + "\", []]}";
            
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);
            string eventId = "";

            // --- STEP 1: Get Event ID ---
            using (UnityWebRequest request = new UnityWebRequest(baseUrl, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                try
                {
                    await request.SendWebRequest().ToUniTask();

                    if (request.result == UnityWebRequest.Result.Success)
                    {
                        var evtRes = JsonUtility.FromJson<GradioEventRes>(request.downloadHandler.text);
                        if (evtRes != null && !string.IsNullOrEmpty(evtRes.event_id))
                        {
                            eventId = evtRes.event_id;
                        }
                        else
                        {
                            Debug.LogWarning("Raw bot reply (no event_id): " + request.downloadHandler.text);
                            ShowErrorMessage("Invalid response format. Retrying without queue maybe.");
                        }
                    }
                    else
                    {
                        ShowErrorMessage("Connection error getting session.");
                        Debug.LogError($"AI Chat API Session Error: {request.error}\nRes: {request.downloadHandler.text}\nURL: {baseUrl}");
                    }
                }
                catch (Exception ex)
                {
                    ShowErrorMessage("Failed to start AI session.");
                    Debug.LogError($"AI Chat Session Exception: {ex.Message}");
                }
            }

            // --- STEP 2: Poll Server-Sent Events ---
            if (!string.IsNullOrEmpty(eventId))
            {
                string streamUrl = baseUrl + "/" + eventId;
                using (UnityWebRequest sseRequest = UnityWebRequest.Get(streamUrl))
                {
                    sseRequest.downloadHandler = new DownloadHandlerBuffer();
                    sseRequest.SetRequestHeader("Accept", "text/event-stream");

                    try
                    {
                        await sseRequest.SendWebRequest().ToUniTask();
                        
                        if (sseRequest.result == UnityWebRequest.Result.Success)
                        {
                            string text = sseRequest.downloadHandler.text;
                            string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                            bool nextLineIsData = false;
                            string finalData = "";

                            for (int i = 0; i < lines.Length; i++)
                            {
                                if (lines[i].StartsWith("event: complete"))
                                {
                                    nextLineIsData = true;
                                }
                                else if (nextLineIsData && lines[i].StartsWith("data: "))
                                {
                                    finalData = lines[i].Substring(6); // remove "data: "
                                    break;
                                }
                            }

                            if (!string.IsNullOrEmpty(finalData))
                            {
                                // Parse the JSON array using Dummy wrapper
                                string mockJson = "{\"data\":" + finalData + "}";
                                var dataArr = JsonUtility.FromJson<GradioResponse>(mockJson);
                                
                                if (dataArr != null && dataArr.data.Length > 0)
                                {
                                    // Make sure it doesn't give us null if the bot crashed
                                    string botReply = string.IsNullOrEmpty(dataArr.data[0]) ? "No message found." : dataArr.data[0];
                                    AddMessageToUI(botName, botReply, false);
                                }
                                else
                                {
                                    AddMessageToUI(botName, "Could not map final data array properly.", false);
                                }
                            }
                            else
                            {
                                Debug.LogWarning("Stream log: " + text);
                                AddMessageToUI(botName, "Bot stream finished with no complete data event.", false);
                            }
                        }
                        else
                        {
                            ShowErrorMessage("Failed to listen to AI stream.");
                            Debug.LogError($"SSE Error: {sseRequest.error}");
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowErrorMessage("SSE Stream exception.");
                        Debug.LogError($"SSE Exception: {ex.Message}");
                    }
                }
            }

            isSending = false;
        }

        private void AddMessageToUI(string senderName, string msg, bool isPlayer)
        {
            if (chatContainer == null) return;

            ChatEntry entryPrefab = isPlayer ? playerChatEntryPrefab : botChatEntryPrefab;
            if (entryPrefab == null) return;

            ChatEntry entry = Instantiate(entryPrefab, chatContainer);

            Sprite icon = null;
            Sprite frame = null;

            if (isPlayer)
            {
                icon = GetIcon(PlayerSave.GetPlayerIcon());
                frame = GetFrame(PlayerSave.GetPlayerFrame());
            }
            else
            {
                icon = botIcon;
                frame = botFrame;
            }

            entry.Setup(senderName, msg, icon, frame, isPlayer ? "player" : "bot");

            StartCoroutine(AutoScrollToBottom());
        }

        private void ShowErrorMessage(string msg)
        {
            if (errorMessage != null)
            {
                errorMessage.text = msg;
                errorMessage.gameObject.SetActive(true);
                StartCoroutine(HideErrorMessageAfterDelay(3f));
            }
        }

        private IEnumerator HideErrorMessageAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (errorMessage != null)
                errorMessage.gameObject.SetActive(false);
        }

        private IEnumerator AutoScrollToBottom()
        {
            yield return new WaitForEndOfFrame();
            if (scrollRect != null) scrollRect.verticalNormalizedPosition = 0f;
        }

        public Sprite GetIcon(string iconId)
        {
            if (GameInstance.Singleton == null || GameInstance.Singleton.iconItems == null) return null;
            return GameInstance.Singleton.iconItems.FirstOrDefault(item => item.iconId == iconId)?.icon;
        }

        public Sprite GetFrame(string frameId)
        {
            if (GameInstance.Singleton == null || GameInstance.Singleton.frameItems == null) return null;
            return GameInstance.Singleton.frameItems.FirstOrDefault(item => item.frameId == frameId)?.icon;
        }
    }
}
