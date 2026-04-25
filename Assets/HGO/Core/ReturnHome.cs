using UnityEngine;
using UnityEngine.SceneManagement;

namespace HGO
{
    /// <summary>
    /// This class handles scene switching to the home screen or any specified scene.
    /// The default scene is "Home", but it can be changed via the Inspector.
    /// The LoadingManager is used to show a loading screen during the transition.
    /// </summary>
    public class ReturnHome : MonoBehaviour
    {
        [Header("Scene Name Settings")]
        [Tooltip("Name of the scene to switch to. Defaults to 'Home'.")]
        public string sceneName = "Home"; // Editable string with default value "Home"

        /// <summary>
        /// Switches the current scene to the one specified by the sceneName variable.
        /// Uses the LoadingManager to display a loading screen during the transition.
        /// If no custom scene is set, it defaults to switching to the "Home" scene.
        /// </summary>
        public void SwitchToHomeScene()
        {
            if (GameplayManager.Singleton != null)
            {
                GameplayManager.Singleton.PauseGame();
            }
            if(GameManager.Singleton != null)
            {
                // Analytics: Track Surrender (Level End)
                if (GameplayManager.Singleton != null && GameInstance.Singleton != null && GameInstance.Singleton.characterEntity != null)
                {
                    var gi = GameInstance.Singleton;
                    int mapId = GameManager.Singleton.GetCurrentMapId();
                    
                    int score = GameplayManager.Singleton.GetMonstersKilled();
                    int survivalTime = GameplayManager.Singleton.GetSurvivalTime();
                    int duration = (int)(survivalTime - GameplayManager.Singleton.GetTimeRemaining());

                    // Log Level End with Success=false (Surrender/Quit is a fail)
                    FirebaseAnalyticsHandler.LogLevelEnd(mapId, gi.characterEntity.name, 1, false, score, duration);
                }
                GameManager.Singleton.ReturnToMainMenu();
            }
        }
    }
}
