using UnityEngine;
using UnityEngine.UI;
using HGO;

namespace HGO
{
    [RequireComponent(typeof(Button))]
    public class WatchAdButton : MonoBehaviour
    {
        private Button myButton;

        void Start()
        {
            myButton = GetComponent<Button>();
            myButton.onClick.AddListener(OnWatchAdClicked);

            // Analytics: Track demand (Button Shown)
            FirebaseAnalyticsHandler.LogAdImpression("rewarded_diamonds", "button_shown", "LobbyUI");
        }

        void OnWatchAdClicked()
        {
            // Manager existed from Login Scene, call Instance
            if (GameAdsManager.Instance != null)
            {
                GameAdsManager.Instance.ShowRewardedAd("rewarded_diamonds");
            }
            else
            {
                Debug.LogError("GameAdsManager not found! Make sure to start from Login/Splash scene.");
            }
        }
    }
}
