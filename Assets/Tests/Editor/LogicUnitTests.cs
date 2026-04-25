using NUnit.Framework;
using HGO;
using System.Collections.Generic;
using UnityEngine;

namespace Tests.Editor
{
    public class LogicUnitTests
    {
        // --- 1. XP / Leveling Logic Tests ---
        // Simulating the logic found in GameplayManager without needing the MonoBehaviour
        
        [Test]
        public void Calculate_LevelUp_Thresholds()
        {
            // Setup mock data based on reasonable game values
            int[] xpToNextLevel = new int[] { 0, 100, 250, 500, 1000 };
            
            // Logic being tested: Can we determine the correct level for a given total XP?
            
            // Case 1: 50 XP -> Level 1 (0-100 range)
            Assert.AreEqual(1, CalculateLevel(50, xpToNextLevel));

            // Case 2: 150 XP -> Level 2 (100-250 range)
            Assert.AreEqual(2, CalculateLevel(150, xpToNextLevel));

            // Case 3: Exact boundary (100 XP) -> Should be Level 2
            Assert.AreEqual(2, CalculateLevel(100, xpToNextLevel));
        }

        // Helper function mimicking GameplayManager level logic
        private int CalculateLevel(int totalXP, int[] table)
        {
            int level = 1;
            // Iterate through table. If totalXP >= step, we qualify for that level.
            // Note: table index usually matches level. 
            // table[1] is requirement for Level 2.
            for (int i = 1; i < table.Length; i++)
            {
                if (totalXP >= table[i])
                {
                    level = i + 1;
                }
                else break;
            }
            return level;
        }

        // --- 2. Damage Math Tests ---
        // Verifying the math formula: (Base - Defense) * Multipliers

        [Test]
        public void Calculate_Damage_Formula()
        {
            float incomingDamage = 50f;
            float defense = 10f;
            float minDamage = 1f;

            // Logic: Damage = Max(Damage - Defense, Min)
            float finalDamage = Mathf.Max(incomingDamage - defense, minDamage);

            Assert.AreEqual(40f, finalDamage);
        }

        [Test]
        public void Calculate_Damage_WithHighDefense()
        {
            float incomingDamage = 10f;
            float defense = 999f;
            float minDamage = 1f; // Game rule: always deal at least 1 damage

            float finalDamage = Mathf.Max(incomingDamage - defense, minDamage);

            Assert.AreEqual(1f, finalDamage, "Damage should never drop below minDamage");
        }
    }
}
