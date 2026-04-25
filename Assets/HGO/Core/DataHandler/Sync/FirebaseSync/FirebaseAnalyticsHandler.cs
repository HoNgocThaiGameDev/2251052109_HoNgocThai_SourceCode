#if FIREBASE
using Firebase.Analytics;
using UnityEngine;

namespace HGO
{
    /// <summary>
    /// Wrapper đơn giản cho Firebase Analytics - Chỉ theo dõi Retention (Login).
    /// </summary>
    public static class FirebaseAnalyticsHandler
    {
        /// <summary>
        /// Ghi nhận sự kiện đăng nhập để đo Retention.
        /// </summary>
        /// <param name="method">"email", "google", "anonymous"</param>
        public static void LogLogin(string method)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] Login: method={method}");
#endif
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLogin, 
                new Parameter(FirebaseAnalytics.ParameterMethod, method));
        }

        /// <summary>
        /// Ghi nhận sự kiện nạp tiền thật (IAP) để theo dõi doanh thu.
        /// </summary>
        public static void LogIAP(string transactionId, string currency, double value, string itemId, string itemName)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] Purchase: item={itemName}, value={value} {currency}");
#endif
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventPurchase,
                new Parameter("transaction_id", transactionId ?? ""),
                new Parameter("currency", currency),
                new Parameter("value", value),
                new Parameter("item_id", itemId),
                new Parameter("item_name", itemName));
        }

        /// <summary>
        /// Ghi nhận sự kiện lên cấp để đo Progression.
        /// </summary>
        /// <param name="level">Cấp độ mới đạt được</param>
        /// <param name="characterName">Loại: "Account", "Char_X", "Mastery_X", "BattlePass"</param>
        public static void LogLevelUp(int level, string characterName)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] LevelUp: level={level}, character={characterName}");
#endif
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelUp,
                new Parameter(FirebaseAnalytics.ParameterLevel, level),
                new Parameter("character", characterName));
        }

        /// <summary>
        /// Ghi nhận sự kiện mở khóa nội dung (Map, Quest, Achievement).
        /// </summary>
        /// <param name="achievementId">ID achievement, ví dụ: "UnlockMap_5", "Quest_10"</param>
        public static void LogUnlockAchievement(string achievementId)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] UnlockAchievement: id={achievementId}");
#endif
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventUnlockAchievement,
                new Parameter("achievement_id", achievementId));
        }

        /// <summary>
        /// Ghi nhận sự kiện tiêu tiền ảo (Spend Virtual Currency).
        /// </summary>
        /// <param name="currencyName">Loại tiền (ví dụ: "Gold", "Gem")</param>
        /// <param name="value">Số lượng tiêu</param>
        /// <param name="itemName">Mua cái gì (ví dụ: "Shop_Item_X", "Upgrade_Item_Y")</param>
        public static void LogSpendCurrency(string currencyName, int value, string itemName)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] SpendCurrency: {value} {currencyName} for {itemName}");
#endif
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventSpendVirtualCurrency,
                new Parameter(FirebaseAnalytics.ParameterVirtualCurrencyName, currencyName),
                new Parameter(FirebaseAnalytics.ParameterValue, value),
                new Parameter(FirebaseAnalytics.ParameterItemName, itemName));
        }

        /// <summary>
        /// Ghi nhận sự kiện nhận tiền ảo (Earn Virtual Currency).
        /// </summary>
        /// <param name="currencyName">Loại tiền (ví dụ: "Gold", "Gem")</param>
        /// <param name="value">Số lượng nhận</param>
        /// <param name="source">Nguồn nhận (ví dụ: "DailyReward", "Quest", "Match")</param>
        public static void LogEarnCurrency(string currencyName, int value, string source)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] EarnCurrency: {value} {currencyName} from {source}");
#endif
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventEarnVirtualCurrency,
                new Parameter(FirebaseAnalytics.ParameterVirtualCurrencyName, currencyName),
                new Parameter(FirebaseAnalytics.ParameterValue, value),
                new Parameter("source", source));
        }

        /// <summary>
        /// Ghi nhận sự kiện bắt đầu màn chơi (Level Start).
        /// </summary>
        public static void LogLevelStart(int mapId, string characterName, int difficulty)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] LevelStart: Map_{mapId}, Char={characterName}, Diff={difficulty}");
#endif
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelStart,
                new Parameter("map_name", $"Map_{mapId}"), // Renamed from level_name due to user request
                new Parameter("character", characterName),
                new Parameter("difficulty", difficulty));
        }

        /// <summary>
        /// Ghi nhận sự kiện kết thúc màn chơi (Level End).
        /// </summary>
        public static void LogLevelEnd(int mapId, string characterName, int difficulty, bool isWin, int score, int durationSeconds)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] LevelEnd: Map_{mapId}, Win={isWin}, Score={score}, Time={durationSeconds}s");
#endif
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelEnd,
                new Parameter("map_name", $"Map_{mapId}"), // Renamed from level_name due to user request
                new Parameter(FirebaseAnalytics.ParameterSuccess, isWin ? 1 : 0),
                new Parameter(FirebaseAnalytics.ParameterScore, score),
                new Parameter("duration", durationSeconds),
                new Parameter("character", characterName));
        }

        // -------------------------------------------------------------------
        // PHASE 4: SOCIAL & SYSTEM HELPERS
        // -------------------------------------------------------------------

        /// <summary>
        /// Ghi nhận tương tác xã hội (Add Friend, Invite).
        /// </summary>
        /// <param name="action">"add_friend", "invite_friend", "accept_invite"</param>
        /// <param name="targetType">"friend_list", "lobby_coop", "game_over"</param>
        public static void LogSocialEvent(string action, string targetType)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] Social: action={action}, target={targetType}");
#endif
            FirebaseAnalytics.LogEvent("social_interaction",
                new Parameter("action", action),
                new Parameter("target_type", targetType));
        }

        /// <summary>
        /// Ghi nhận lỗi hệ thống để debug (System Health).
        /// </summary>
        /// <param name="errorArea">"login", "payment", "gameplay", "connection"</param>
        /// <param name="errorMessage">Chi tiết lỗi (ngắn gọn)</param>
        public static void LogError(string errorArea, string errorMessage)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] Error: area={errorArea}, msg={errorMessage}");
#endif
            FirebaseAnalytics.LogEvent("game_error",
                new Parameter("error_area", errorArea),
                new Parameter("error_message", errorMessage));
        }

        /// <summary>
        /// Ghi nhận thay đổi cài đặt của người chơi (User Settings).
        /// </summary>
        /// <param name="settingName">"language", "graphic_quality", "bgsound"</param>
        /// <param name="value">"vi", "high", "0.8"</param>
        public static void LogSettingChange(string settingName, string value)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] Setting: {settingName}={value}");
#endif
            FirebaseAnalytics.LogEvent("setting_change",
                new Parameter("setting_name", settingName),
                new Parameter("value", value));
        }
        /// <summary>
        /// Ghi nhận hiển thị quảng cáo (Ad Impression).
        /// </summary>
        public static void LogAdImpression(string adUnit, string adFormat, string adPlatform)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] AdImpression: {adUnit} ({adFormat}) - {adPlatform}");
#endif
            FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventAdImpression,
                new Parameter(FirebaseAnalytics.ParameterAdUnitName, adUnit),
                new Parameter(FirebaseAnalytics.ParameterAdFormat, adFormat),
                new Parameter("ad_platform", adPlatform));
        }

        /// <summary>
        /// Ghi nhận click vào quảng cáo (Ad Click).
        /// </summary>
        public static void LogAdClick(string adUnit)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] AdClick: {adUnit}");
#endif
            FirebaseAnalytics.LogEvent("ad_click_custom", // Custom event 
                new Parameter("ad_unit_name", adUnit));
        }

        /// <summary>
        /// Ghi nhận lỗi tải/hiện quảng cáo (Ad Fail).
        /// </summary>
        public static void LogAdFail(string adUnit, string error)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] AdFail: {adUnit} - {error}");
#endif
            FirebaseAnalytics.LogEvent("ad_fail_custom",
                new Parameter("ad_unit_name", adUnit),
                new Parameter("error_message", error));
        }

        /// <summary>
        /// Đặt thuộc tính người dùng (User Property) để phân nhóm user.
        /// </summary>
        public static void SetUserProperty(string name, string value)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] SetUserProperty: {name} = {value}");
#endif
            FirebaseAnalytics.SetUserProperty(name, value);
        }
        /// <summary>
        /// Ghi nhận hiệu năng thiết bị (Cuối màn chơi).
        /// </summary>
        public static void LogPerformance(float avgFps, float minFps, int ramUsageMB, string deviceModel)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analytics] Performance: FPS Avg={avgFps:F1}, Min={minFps:F1}, RAM={ramUsageMB}MB, Device={deviceModel}");
#endif
            FirebaseAnalytics.LogEvent("performance_metrics",
                new Parameter("avg_fps", avgFps),
                new Parameter("min_fps", minFps),
                new Parameter("ram_usage", ramUsageMB),
                new Parameter("device_model", deviceModel));
        }
    }
}
#endif
