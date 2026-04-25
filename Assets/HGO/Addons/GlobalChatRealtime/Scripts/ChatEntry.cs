using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HGO
{
    /// <summary>
    /// Represents a chat message entry in the UI.
    /// Auto-resizes the root RectTransform so the background scales with message text.
    /// </summary>
    public class ChatEntry : MonoBehaviour
    {
        public TextMeshProUGUI playerName;   // Text component for player's name
        public TextMeshProUGUI message;      // Text component for the message
        public Image playerIcon;             // Image component for player's icon
        public Image playerFrame;            // Image component for player's frame
        public Image background;             // Background image for highlighting
        public Sprite highlightedBackgroundSprite; // Sprite for highlighted background

        [Header("Auto-Resize Settings")]
        [Tooltip("Reference to the messageBox RectTransform (parent of Message text)")]
        public RectTransform messageBoxRect; // Assign messageBox GameObject in Inspector

        [Tooltip("Extra space above messageBox content")]
        public float topPadding = 30f;

        [Tooltip("Extra space below messageBox content")]
        public float bottomPadding = 10f;

        [Tooltip("Minimum height of the chat entry")]
        public float minHeight = 100f;

        private string playerId;

        /// <summary>
        /// Sets up the chat entry with provided information.
        /// </summary>
        public void Setup(string _playerName, string _message, Sprite _playerIcon, Sprite _playerFrame, string _playerId)
        {
            playerName.text = _playerName;
            message.text = _message;
            playerIcon.sprite = _playerIcon;
            playerFrame.sprite = _playerFrame;
            playerId = _playerId;

            // Auto-resize the root to match message content
            StartCoroutine(RefreshLayout());
        }

        /// <summary>
        /// Waits for layout system to finish, then resizes root RectTransform
        /// so that Background (which stretches via anchors) covers the full messageBox.
        /// </summary>
        private IEnumerator RefreshLayout()
        {
            // Wait for end of frame so TMP and ContentSizeFitter finish calculating
            yield return new WaitForEndOfFrame();

            if (messageBoxRect == null)
            {
                // Fallback: try to find messageBox as child of background
                if (background != null)
                {
                    Transform mb = background.transform.Find("messageBox");
                    if (mb != null) messageBoxRect = mb.GetComponent<RectTransform>();
                }
            }

            if (messageBoxRect == null) yield break;

            // Force TMP to recalculate text metrics
            message.ForceMeshUpdate();

            // Force Unity layout system to rebuild from messageBox upward
            LayoutRebuilder.ForceRebuildLayoutImmediate(messageBoxRect);

            // Wait one more frame for layout to settle
            yield return new WaitForEndOfFrame();

            // Calculate new root height based on messageBox actual height
            float messageBoxHeight = messageBoxRect.rect.height;
            float newHeight = Mathf.Max(minHeight, messageBoxHeight + topPadding + bottomPadding);

            // Apply to root RectTransform (this object)
            RectTransform rootRT = GetComponent<RectTransform>();
            rootRT.sizeDelta = new Vector2(rootRT.sizeDelta.x, newHeight);

            // Also resize Background if it doesn't use stretch anchors
            // (e.g., MyChatEntryPrefab uses center anchors on Background)
            if (background != null)
            {
                RectTransform bgRT = background.GetComponent<RectTransform>();
                if (bgRT != null)
                {
                    // Check if Background uses stretch anchors (0,0 → 1,1)
                    bool isStretched = bgRT.anchorMin == Vector2.zero && bgRT.anchorMax == Vector2.one;
                    if (!isStretched)
                    {
                        // Manually resize Background to match root height
                        bgRT.sizeDelta = new Vector2(bgRT.sizeDelta.x, newHeight);
                    }
                    // If stretched, it auto-resizes with parent - no action needed
                }
            }

            // Force the parent container (Content) to recalculate layout
            // so entries don't overlap after resize
            if (rootRT.parent != null)
            {
                RectTransform parentRT = rootRT.parent.GetComponent<RectTransform>();
                if (parentRT != null)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(parentRT);
                }
            }
        }

        /// <summary>
        /// Highlights the message by changing the background sprite.
        /// </summary>
        public void HighlightMessage()
        {
            if (background != null && highlightedBackgroundSprite != null)
            {
                background.sprite = highlightedBackgroundSprite;
            }
        }
    }
}
