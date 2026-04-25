using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace HGO
{
    /// <summary>
    /// Represents the mini chat entry displayed in other menus.
    /// </summary>
    public class MiniChatEntry : MonoBehaviour
    {
        public TextMeshProUGUI playerName;   // Text component for player's name
        public TextMeshProUGUI message;      // Text component for the message
        public Image playerIcon;             // Image component for player's icon
        public Image playerFrame;            // Image component for player's frame

        /// <summary>
        /// Sets up the mini chat entry with the latest message.
        /// </summary>
        public void Setup(string _playerName, string _message, Sprite _playerIcon, Sprite _playerFrame)
        {
            playerName.text = _playerName;
            message.text = _message;
            playerIcon.sprite = _playerIcon;
            playerFrame.sprite = _playerFrame;
        }
    }
}
