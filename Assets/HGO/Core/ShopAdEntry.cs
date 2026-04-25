using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace HGO
{
    public class ShopAdEntry : MonoBehaviour
    {
        [Header("UI Elements")]
        public Button watchAdButton;
        [Tooltip("Text for displaying the item's name/title.")]
        public TextMeshProUGUI titleText;
        [Tooltip("Text for displaying the reward description.")]
        public TextMeshProUGUI descriptionText;
        [Tooltip("Text on the button (e.g. 'Watch Ad').")]
        public TextMeshProUGUI buttonText;
        [Tooltip("Icon of the item.")]
        public Image icon; 

        [Header("Config")]
        [SerializeField] private string placementID = "iapshop_rewards";

        private void Start()
        {
            if (watchAdButton != null)
            {
                Debug.Log("[ShopAdEntry] WatchAdButton Found! Adding Listener.");
                watchAdButton.onClick.RemoveAllListeners();
                watchAdButton.onClick.AddListener(OnWatchAdClicked);

                // Analytics: Track demand (Button Shown)
                FirebaseAnalyticsHandler.LogAdImpression(placementID, "button_shown", "ShopUI");
            }
            else
            {
                Debug.LogError("[ShopAdEntry] WatchAdButton is NULL! Please link it in the Inspector.");
            }

            if (buttonText != null)
            {
                buttonText.text = "Watch Ad";
            }
        }

        private void OnWatchAdClicked()
        {
            Debug.Log($"[ShopAdEntry] Button Clicked! Calling GameAdsManager with placement: {placementID}");
            if (GameAdsManager.Instance != null)
            {
                GameAdsManager.Instance.ShowRewardedAd(placementID);
            }
            else
            {
                Debug.LogError("[ShopAdEntry] GameAdsManager.Instance is null!");
            }
        }

        /// <summary>
        /// Setup UI from IAPItem config
        /// </summary>
        public void SetItemInfo(IAPItem item, string name, string desc)
        {
            if (item == null) return;

            if(titleText) titleText.text = name;
            if(descriptionText) descriptionText.text = desc;
            if(icon) icon.sprite = item.itemIcon;
            
            // Optional: Update button text if needed, or keep "Watch Ad"
            if(buttonText) buttonText.text = "Watch Ad";
        }
    }
}
