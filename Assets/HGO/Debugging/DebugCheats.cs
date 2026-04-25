using UnityEngine;
using HGO;

namespace HGO.Debugging
{
    /// <summary>
    /// Helper script for Manual Testing. Attach to a GameObject in the scene (e.g. GameManager).
    /// </summary>
    public class DebugCheats : MonoBehaviour
    {
        void Update()
        {
            // Only working in Editor or Dev Builds
            if (!Debug.isDebugBuild && !Application.isEditor) return;

            // P: Add XP
            if (Input.GetKeyDown(KeyCode.P))
            {
                var player = FindObjectOfType<CharacterStatsComponent>();
                if (player)
                {
                    player.AddXP(100);
                    Debug.Log("[Cheat] Added 100 XP");
                }
            }

            // H: Heal
            if (Input.GetKeyDown(KeyCode.H))
            {
                var player = FindObjectOfType<CharacterStatsComponent>();
                if (player)
                {
                    player.HealHP(50);
                    Debug.Log("[Cheat] Healed 50 HP");
                }
            }

            // D: Damage Self
            if (Input.GetKeyDown(KeyCode.D))
            {
                var player = FindObjectOfType<CharacterStatsComponent>();
                if (player)
                {
                    player.ReceiveDamage(10);
                    Debug.Log("[Cheat] Took 10 Damage");
                }
            }
        }
    }
}
