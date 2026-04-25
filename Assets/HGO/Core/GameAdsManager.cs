using UnityEngine;
using VoxelBusters.AdsKit;
using VoxelBusters.AdsKit.Adapters; // For AdMobConsentFormProvider
using VoxelBusters.CoreLibrary; // For Error
using HGO; // For MonetizationManager

namespace HGO // Use namespace to be consistent
{
    public class GameAdsManager : MonoBehaviour, IAdLifecycleEventListener
    {
        public static GameAdsManager Instance { get; private set; }

        [Header("Configuration")]
        [SerializeField] private string rewardedPlacementId = "rewarded_diamonds";
        [SerializeField] private string shopPlacementId = "iapshop_rewards"; // New real placement
        [SerializeField] private int defaultRewardAmount = 10;

        public int CallbackOrder => 0;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // Debug the current state
            Debug.Log($"[GameAdsManager] Start. IsInitialised: {AdsManager.IsInitialised}");

            if (!AdsManager.IsInitialised)
            {
                Debug.Log("[GameAdsManager] Initialising Ads SDK with DefaultAlwaysAuthorizedConsentFormProvider...");
                // Use Default provider to bypass complex consent flow for testing
                AdsManager.Initialise(new VoxelBusters.AdsKit.DefaultAlwaysAuthorizedConsentFormProvider());
            }
        }

        private void OnEnable()
        {
            // Register this class to receive ad callbacks
            AdsManager.RegisterListener(this);
        }

        private void OnDisable()
        {
            AdsManager.UnregisterListener(this);
        }

        /// <summary>
        /// Call this method to show a rewarded ad for diamonds.
        /// </summary>
        public void ShowRewardedAd(string placementID)
        {
            if (IsRewardedAdReady(placementID))
            {
                Debug.Log($"[GameAdsManager] Showing Ad: {placementID}");
                AdsManager.ShowAd(placementID);
            }
            else
            {
                Debug.LogWarning($"[GameAdsManager] Ad placement {placementID} is not ready yet.");
                // Ensure it's loading if not auto-loaded
                AdsManager.LoadAd(placementID);
            }
        }




        public bool IsRewardedAdReady(string placementID = null)
        {
            string idToCheck = string.IsNullOrEmpty(placementID) ? rewardedPlacementId : placementID;
            return AdsManager.GetAdPlacementState(idToCheck) == AdPlacementState.Ready;
        }

        #region IAdLifecycleEventListener Implementation

        public void OnInitialisationComplete(InitialiseResult result)
        {
            Debug.Log("[GameAdsManager] Ads SDK Initialized Successfully.");
        }

        public void OnInitialisationFail(Error error)
        {
            Debug.LogError($"[GameAdsManager] Ads SDK Init Failed: {error.Description}");
        }

        public void OnLoadAdComplete(string placement, LoadAdResult result)
        {
            Debug.Log($"[GameAdsManager] Ad Loaded: {placement}");
        }

        public void OnLoadAdFail(string placement, Error error)
        {
            // Don't spam error log for no fill, but good to know
            Debug.LogWarning($"[GameAdsManager] Ad Load Failed {placement}: {error.Description}");
        }

        public void OnShowAdStart(string placement)
        {
            Debug.Log($"[GameAdsManager] Ad Started: {placement}");
            
            // Centralized Analytics Call
            FirebaseAnalyticsHandler.LogAdImpression(placement, "rewarded_video", "AdMob");
        }


        public void OnShowAdClick(string placement) 
        {
             Debug.Log($"[GameAdsManager] Ad Clicked: {placement}");
             FirebaseAnalyticsHandler.LogAdClick(placement);
        }

        public void OnShowAdComplete(string placement, ShowAdResult result)
        {
            Debug.Log($"[GameAdsManager] Ad Completed: {placement}");
            // Resume game audio/logic here
        }

        public void OnShowAdFail(string placement, Error error)
        {
            Debug.LogError($"[GameAdsManager] Show Ad Failed {placement}: {error.Description}");
            FirebaseAnalyticsHandler.LogAdFail(placement, error.Description);
        }

        public void OnAdImpressionRecorded(string placement) { }

        public void OnAdPaid(string placement, AdTransaction transaction) { }

        public void OnAdReward(string placement, AdReward reward)
        {
            Debug.Log($"[GameAdsManager] Raw Reward Received: {reward.Amount} (Type: {reward.Type}) | Default in Code: {defaultRewardAmount}");

            // Check against BOTH valid placements
            if (placement == rewardedPlacementId || placement == shopPlacementId) 
            {
                // Determine amount: use ad value if > 0, otherwise default
                int amountToAdd = (int)reward.Amount;
                if (amountToAdd <= 0) 
                {
                    Debug.LogWarning($"[GameAdsManager] Reward amount from SDK is {amountToAdd}. Using default: {defaultRewardAmount}");
                    amountToAdd = defaultRewardAmount;
                }
                else
                {
                     Debug.Log($"[GameAdsManager] Using Reward amount from SDK: {amountToAdd}");
                }

                // Add Diamonds
                int currentDiamonds = MonetizationManager.GetCurrency("DM");
                MonetizationManager.SetCurrency("DM", currentDiamonds + amountToAdd);

                Debug.Log($"[GameAdsManager] Added {amountToAdd} Diamonds. New Balance: {currentDiamonds + amountToAdd}");

                // Analytics: Earn Virtual Currency
                FirebaseAnalyticsHandler.LogEarnCurrency("Diamonds", amountToAdd, $"Ads_Reward_{placement}");
                
                // Analytics: User Segmentation (Ads Watched Today)
                TrackAdWatchCount();
            }

        }

        private void TrackAdWatchCount()
        {
            string dateKey = "ads_date_" + System.DateTime.Now.ToString("yyyyMMdd");
            string countKey = "ads_count_today";
            string lastDate = PlayerPrefs.GetString("last_ads_date", "");
            
            int currentCount = 0;

            // Reset count if new day
            if (lastDate != dateKey)
            {
                PlayerPrefs.SetString("last_ads_date", dateKey);
                PlayerPrefs.SetInt(countKey, 0);
            }
            else
            {
                currentCount = PlayerPrefs.GetInt(countKey, 0);
            }

            // Increment
            currentCount++;
            PlayerPrefs.SetInt(countKey, currentCount);
            PlayerPrefs.Save();

            Debug.Log($"[GameAdsManager] Ads Watched Today: {currentCount}");

            // Sync to Firebase User Property
            FirebaseAnalyticsHandler.SetUserProperty("ads_watched_today", currentCount.ToString());
        }

        #endregion
    }
}
