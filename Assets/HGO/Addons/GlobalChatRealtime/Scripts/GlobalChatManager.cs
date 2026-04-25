using HGO; using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Auth;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using System; // For exception handling
using Firebase.Extensions; // For ContinueWithOnMainThread

namespace HGO
{
    /// <summary>
    /// Manages the global chat system, including sending and receiving messages in real-time.
    /// </summary>
    public class GlobalChatManager : MonoBehaviour
    {
        [Header("UI Elements")]
        public GameObject UIChat;                     // UI GameObject for the chat
        public ChatEntry chatEntryPrefab;            // Prefab for other players' messages
        public ChatEntry playerChatEntryPrefab;      // Prefab for player's own messages
        public Transform chatContainer;              // Container for chat entries
        public MiniChatEntry miniChatEntry;          // Reference to the mini chat entry
        public TextMeshProUGUI errorMessage;         // Text component to display error messages
        public TMP_InputField messageInputField;     // Input field for typing messages
        public TextMeshProUGUI characterCounter;     // Text component to display character count
        public ScrollRect scrollRect;                // ScrollRect component for the chat
        public Button sendButton;                    // Button to send messages

        [Header("Message Settings")]
        public int maxMessages = 20;                  // Maximum number of messages to fetch from Firebase
        public int maxDisplayedMessages = 25;         // Maximum number of messages to display on the UI
        public int messageCharacterLimit = 500;       // Maximum characters per message

        [Header("Anti-Spam Settings")]
        public float messageCooldown = 2f;            // Cooldown time between messages
        public int maxMessagesPerMinute = 15;         // Maximum messages allowed per minute

        [Header("Highlight Message Settings")]
        public string highlightCurrencyId;            // Currency ID required to highlight message
        public int highlightCurrencyCost;             // Cost to highlight a message
        public Toggle highlightToggle;                // UI toggle to select message highlighting

        [Header("Firebase Settings")]
        public string databaseURL = ""; // Firebase Realtime Database URL

        private DatabaseReference chatDatabaseReference;
        private FirebaseAuth auth;
        private List<ChatMessage> messages = new List<ChatMessage>();
        private float lastMessageTime;
        private Queue<float> messageTimestamps = new Queue<float>();
        private bool shouldAutoScroll = true;         // Flag to determine if auto-scroll should occur
        private bool isFirstLoad = true;              // Flag to check if it's the first time loading chat

        void Start()
        {
            // Assign the send button listener
            if (sendButton != null)
            {
                sendButton.onClick.AddListener(SendMessageToChat);
            }
            else
            {
                Debug.LogError("Send Button is not assigned in the inspector.");
            }

            // Initialize Firebase
            InitializeFirebase();

            // Assign the scroll view listener
            if (scrollRect != null)
            {
                scrollRect.onValueChanged.AddListener(OnScrollChanged);
            }
            else
            {
                Debug.LogError("ScrollRect is not assigned in the inspector.");
            }

            // Initially hide the chat UI
            if (UIChat != null)
            {
                UIChat.SetActive(false);
            }
            else
            {
                Debug.LogError("UIChat GameObject is not assigned in the inspector.");
            }
        }

        public void StopListening() { if (chatDatabaseReference != null) chatDatabaseReference.ValueChanged -= HandleMessageValueChanged; } private void OnDestroy() { StopListening(); } void Update()
        {
            // Update character counter as the player types
            UpdateCharacterCounter();
        }

        /// <summary>
        /// Initializes Firebase authentication and database references.
        /// </summary>
        private void InitializeFirebase()
        {
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                var dependencyStatus = task.Result;
                if (dependencyStatus == DependencyStatus.Available)
                {
                    auth = FirebaseAuth.DefaultInstance;

                    if (auth == null)
                    {
                        Debug.LogError("Firebase Auth is null.");
                        return;
                    }

                    try
                    {
                        FirebaseDatabase database = FirebaseDatabase.GetInstance(databaseURL);
                        chatDatabaseReference = database.GetReference("chat"); // Ensure the node is "chat"

                        if (chatDatabaseReference == null)
                        {
                            Debug.LogError("Database reference is null.");
                            return;
                        }

                        // Only start listening if user is logged in
                        if (auth.CurrentUser != null)
                        {
                            ListenForMessages();
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.LogError($"Exception during InitializeFirebase: {ex.Message}");
                    }
                }
                else
                {
                    Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
                }
            });
        }

        /// <summary>
        /// Opens the chat UI and loads messages accordingly.
        /// </summary>
        public void OpenUIChat()
        {
            if (UIChat == null)
            {
                Debug.LogError("UIChat GameObject is not assigned.");
                return;
            }

            UIChat.SetActive(true);

            if (isFirstLoad)
            {
                // Load the latest messages when opening the chat for the first time
                LoadChatHistory();
                isFirstLoad = false;
            }
            else
            {
                // Update with new messages without reloading the entire history
                UpdateChatUI();
            }
        }

        /// <summary>
        /// Closes the chat UI.
        /// </summary>
        public void CloseUIChat()
        {
            if (UIChat == null)
            {
                Debug.LogError("UIChat GameObject is not assigned.");
                return;
            }

            UIChat.SetActive(false);
        }

        /// <summary>
        /// Loads the chat history by fetching the latest messages.
        /// </summary>
        private void LoadChatHistory()
        {
            if (chatDatabaseReference == null)
            {
                Debug.LogError("Database reference is not initialized.");
                return;
            }

            chatDatabaseReference.OrderByChild("timestamp").LimitToLast(maxMessages).GetValueAsync().ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError("Error loading chat history: " + task.Exception);
                }
                else if (task.IsCompleted)
                {
                    DataSnapshot snapshot = task.Result;
                    HandleMessageSnapshot(snapshot);
                }
            });
        }

        /// <summary>
        /// Starts listening for new messages in the Firebase Realtime Database.
        /// </summary>
        public void StartListening()
        {
            if (chatDatabaseReference == null || auth.CurrentUser == null)
            {
               // Debug.LogError("Database reference is not initialized or user not logged in.");
                return;
            }

            // Avoid double subscription
            chatDatabaseReference.OrderByChild("timestamp").LimitToLast(maxMessages).ValueChanged -= HandleMessageValueChanged;
            chatDatabaseReference.OrderByChild("timestamp").LimitToLast(maxMessages).ValueChanged += HandleMessageValueChanged;
        }

        private void ListenForMessages() => StartListening();

        /// <summary>
        /// Handles incoming data changes from the database and updates the chat UI.
        /// </summary>
        private void HandleMessageValueChanged(object sender, ValueChangedEventArgs args)
        {
            if (args.DatabaseError != null)
            {
                Debug.LogError("DatabaseError: " + args.DatabaseError.Message);
                return;
            }

            HandleMessageSnapshot(args.Snapshot);
        }

        /// <summary>
        /// Processes the DataSnapshot and updates the messages list and UI.
        /// </summary>
        /// <param name="snapshot">The DataSnapshot from Firebase.</param>
        private void HandleMessageSnapshot(DataSnapshot snapshot)
        {
            messages.Clear();

            foreach (DataSnapshot messageSnapshot in snapshot.Children)
            {
                try
                {
                    Dictionary<string, object> messageDict = (Dictionary<string, object>)messageSnapshot.Value;

                    ChatMessage message = new ChatMessage
                    {
                        playerId = messageDict.ContainsKey("playerId") ? messageDict["playerId"].ToString() : "Unknown",
                        playerName = messageDict.ContainsKey("playerName") ? messageDict["playerName"].ToString() : "Unknown",
                        iconId = messageDict.ContainsKey("iconId") ? messageDict["iconId"].ToString() : "default_icon",
                        frameId = messageDict.ContainsKey("frameId") ? messageDict["frameId"].ToString() : "default_frame",
                        message = messageDict.ContainsKey("message") ? messageDict["message"].ToString() : "",
                        timestamp = messageDict.ContainsKey("timestamp") ? Convert.ToInt64(messageDict["timestamp"]) : 0,
                        isHighlighted = messageDict.ContainsKey("isHighlighted") ? Convert.ToBoolean(messageDict["isHighlighted"]) : false
                    };

                    messages.Add(message);
                }
                catch (Exception ex)
                {
                   // Debug.LogError($"Exception during HandleMessageSnapshot: {ex.Message}");
                }
            }

            messages = messages.OrderBy(m => m.timestamp).ToList();

            UpdateChatUI();
            UpdateMiniChatEntry();
        }

        /// <summary>
        /// Updates the main chat UI with the latest messages.
        /// </summary>
        private void UpdateChatUI()
        {
            if (chatContainer == null || !chatContainer.gameObject.activeInHierarchy)
                return;

            foreach (Transform child in chatContainer)
            {
                Destroy(child.gameObject);
            }

            int messagesToDisplay = Mathf.Min(messages.Count, maxDisplayedMessages);

            var recentMessages = messages.Skip(Math.Max(0, messages.Count - messagesToDisplay)).Take(messagesToDisplay).ToList();

            foreach (ChatMessage message in recentMessages)
            {
                ChatEntry entry = message.playerId == auth.CurrentUser.UserId
                    ? Instantiate(playerChatEntryPrefab, chatContainer)
                    : Instantiate(chatEntryPrefab, chatContainer);

                Sprite icon;
                Sprite frame;

                if (message.playerId == auth.CurrentUser.UserId)
                {
                    icon = GetIcon(PlayerSave.GetPlayerIcon());
                    frame = GetFrame(PlayerSave.GetPlayerFrame());
                }
                else
                {
                    icon = GetIcon(message.iconId);
                    frame = GetFrame(message.frameId);
                }

                entry.Setup(message.playerName, message.message, icon, frame, message.playerId);

                if (message.isHighlighted)
                {
                    entry.HighlightMessage();
                }
            }

            if (shouldAutoScroll)
            {
                StartCoroutine(AutoScrollToBottom());
            }
        }


        /// <summary>
        /// Updates the mini chat entry with the most recent message.
        /// </summary>
        private void UpdateMiniChatEntry()
        {
            if (miniChatEntry == null)
            {
                Debug.LogError("MiniChatEntry is not assigned in the inspector.");
                return;
            }

            ChatMessage lastMessage = messages.LastOrDefault();

            if (lastMessage != null)
            {
                miniChatEntry.Setup(
                    lastMessage.playerName,
                    lastMessage.message,
                    GetIcon(lastMessage.iconId),
                    GetFrame(lastMessage.frameId)
                );
            }
        }

        /// <summary>
        /// Sends a message to the chat after performing validations.
        /// </summary>
        public void SendMessageToChat()
        {
            if (!IsAuthenticated())
            {
                ShowErrorMessage("You need to be logged in to send messages.");
                return;
            }

            string messageText = messageInputField.text.Trim();

            if (string.IsNullOrEmpty(messageText))
            {
                ShowErrorMessage("Message cannot be empty.");
                return;
            }

            if (messageText.Length > messageCharacterLimit)
            {
                ShowErrorMessage($"Message exceeds character limit of {messageCharacterLimit} characters.");
                return;
            }

            float currentTime = Time.time;

            if (currentTime - lastMessageTime < messageCooldown)
            {
                ShowErrorMessage($"Please wait {messageCooldown} seconds before sending another message.");
                return;
            }

            // Remove timestamps older than 60 seconds
            while (messageTimestamps.Count > 0 && currentTime - messageTimestamps.Peek() > 60f)
            {
                messageTimestamps.Dequeue();
            }

            if (messageTimestamps.Count >= maxMessagesPerMinute)
            {
                ShowErrorMessage("Message limit per minute reached.");
                return;
            }

            bool highlight = highlightToggle != null && highlightToggle.isOn;

            if (highlight)
            {
                int currentCurrency = MonetizationManager.GetCurrency(highlightCurrencyId);
                if (currentCurrency >= highlightCurrencyCost)
                {
                    MonetizationManager.SetCurrency(highlightCurrencyId, currentCurrency - highlightCurrencyCost);
                }
                else
                {
                    ShowErrorMessage("Insufficient currency to highlight message.");
                    return;
                }
            }

            ChatMessage newMessage = new ChatMessage
            {
                playerId = auth.CurrentUser.UserId,
                playerName = GetPlayerName(),
                iconId = PlayerSave.GetPlayerIcon(),
                frameId = PlayerSave.GetPlayerFrame(),
                message = messageText,
                timestamp = 0, // Will be set by the server
                isHighlighted = highlight
            };

            string key = chatDatabaseReference.Push().Key;

            Dictionary<string, object> messageValues = new Dictionary<string, object>
            {
                { "playerId", newMessage.playerId },
                { "playerName", newMessage.playerName },
                { "iconId", newMessage.iconId },
                { "frameId", newMessage.frameId },
                { "message", newMessage.message },
                { "timestamp", ServerValue.Timestamp },
                { "isHighlighted", newMessage.isHighlighted }
            };

            try
            {
                chatDatabaseReference.Child(key).SetValueAsync(messageValues).ContinueWithOnMainThread(task =>
                {
                    if (task.IsFaulted)
                    {
                        Debug.LogError("Error sending message: " + task.Exception);
                    }
                    else if (task.IsCompleted)
                    {
                        lastMessageTime = currentTime;
                        messageTimestamps.Enqueue(currentTime);
                        messageInputField.text = string.Empty;
                        ScrollToBottom();
                    }
                });
            }
            catch (Exception ex)
            {
                Debug.LogError("Exception during message send: " + ex.Message);
            }
        }

        /// <summary>
        /// Shows an error message to the player.
        /// </summary>
        private void ShowErrorMessage(string message)
        {
            if (errorMessage != null)
            {
                errorMessage.text = message;
                errorMessage.gameObject.SetActive(true);
                StartCoroutine(HideErrorMessageAfterDelay(3f));
            }
            else
            {
                Debug.LogWarning("ErrorMessageText is not assigned in the inspector.");
            }
        }

        /// <summary>
        /// Hides the error message after a delay.
        /// </summary>
        private IEnumerator HideErrorMessageAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (errorMessage != null)
            {
                errorMessage.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Updates the character counter UI as the player types.
        /// </summary>
        private void UpdateCharacterCounter()
        {
            if (characterCounter != null && messageInputField != null)
            {
                int charactersLeft = messageCharacterLimit - messageInputField.text.Length;
                characterCounter.text = charactersLeft.ToString();
            }
        }

        /// <summary>
        /// Handles the scroll view changes to determine if auto-scroll should occur.
        /// </summary>
        /// <param name="position">The current scroll position.</param>
        private void OnScrollChanged(Vector2 position)
        {
            // Se o usu�rio estiver perto do final (por exemplo, menos de 10% do topo), habilita o auto-scroll
            if (scrollRect.verticalNormalizedPosition <= 0.1f)
            {
                shouldAutoScroll = true;
            }
            else
            {
                shouldAutoScroll = false;
            }
        }

        /// <summary>
        /// Auto-scrolls to the bottom of the chat after a short delay to ensure UI updates.
        /// </summary>
        private IEnumerator AutoScrollToBottom()
        {
            // Aguarda a UI atualizar
            yield return new WaitForEndOfFrame();
            scrollRect.verticalNormalizedPosition = 0f;
        }

        /// <summary>
        /// For�a o scroll para a �ltima mensagem.
        /// </summary>
        private void ScrollToBottom()
        {
            StartCoroutine(AutoScrollToBottom());
        }

        /// <summary>
        /// Retrieves the player's icon sprite based on the icon ID.
        /// </summary>
        public Sprite GetIcon(string iconId)
        {
            foreach (IconItem item in GameInstance.Singleton.iconItems)
            {
                if (item.iconId == iconId)
                {
                    return item.icon;
                }
            }
            return null; 
        }

        /// <summary>
        /// Retrieves the player's frame sprite based on the frame ID.
        /// </summary>
        public Sprite GetFrame(string frameId)
        {
            foreach (FrameItem item in GameInstance.Singleton.frameItems)
            {
                if (item.frameId == frameId)
                {
                    return item.icon;
                }
            }
            return null; 
        }

        /// <summary>
        /// Retrieves the player's display name.
        /// </summary>
        public string GetPlayerName()
        {
            return PlayerSave.GetPlayerName();
        }

        /// <summary>
        /// Checks if the user is authenticated.
        /// </summary>
        private bool IsAuthenticated()
        {
            return auth.CurrentUser != null;
        }

        /// <summary>
        /// Represents a chat message structure for Firebase database.
        /// </summary>
        [System.Serializable]
        public class ChatMessage
        {
            public string playerId;
            public string playerName;
            public string iconId;
            public string frameId;
            public string message;
            public long timestamp; // Changed to long
            public bool isHighlighted;
        }
    }
}
