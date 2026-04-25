using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using HGO;

namespace Tests.Editor
{
    public class ScriptableObjectValidationTest
    {
        private T[] FindAssets<T>() where T : ScriptableObject
        {
            string[] guids = AssetDatabase.FindAssets("t:" + typeof(T).ToString());
            T[] assets = new T[guids.Length];
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                assets[i] = AssetDatabase.LoadAssetAtPath<T>(path);
            }
            return assets;
        }

        [Test]
        public void ValidateQuestItems()
        {
            var quests = FindAssets<QuestItem>();
            Assert.IsNotEmpty(quests, "No QuestItems found in project!");

            foreach (var quest in quests)
            {
                Assert.IsFalse(string.IsNullOrEmpty(quest.title), $"Quest '{quest.name}' missing Title");
                Assert.IsFalse(string.IsNullOrEmpty(quest.description), $"Quest '{quest.name}' missing Description");
                
                if (quest.questReward == QuestReward.ItemReward)
                {
                    Assert.IsNotNull(quest.inventoryItem, $"Quest '{quest.name}' has ItemReward type but no InventoryItem assigned");
                }
            }
        }

        [Test]
        public void ValidateCharacterData()
        {
            var characters = FindAssets<CharacterData>();
            if (characters.Length == 0) return;

            foreach (var charData in characters)
            {
                Assert.IsNotNull(charData.characterModel, $"Character '{charData.name}' missing CharacterModel prefab");
                Assert.IsNotNull(charData.baseStats, $"Character '{charData.name}' missing baseStats");
                Assert.Greater(charData.baseStats.baseHP, 0, $"Character '{charData.name}' has invalid BaseHP");
            }
        }

        [Test]
        public void ValidateInventoryItems()
        {
            var items = FindAssets<InventoryItem>();
            foreach (var item in items)
            {
                // Core Data Check
                Assert.IsFalse(string.IsNullOrEmpty(item.itemId), $"Item '{item.name}' is missing 'itemId'");
                Assert.IsFalse(string.IsNullOrEmpty(item.title), $"Item '{item.name}' is missing 'title'");
                Assert.IsNotNull(item.itemIcon, $"Item '{item.name}' is missing 'itemIcon' Sprite");

                // Config Logic Check
                // Valid slots might be "Weapon", "Armor", etc. Just checking it's not empty.
                Assert.IsFalse(string.IsNullOrEmpty(item.slot), $"Item '{item.name}' has no Slot assigned");

                // If it has stats, verify they aren't negative (unless intended, but usually unlikely for base stats)
                if (item.itemStats != null)
                {
                    Assert.GreaterOrEqual(item.itemStats.baseDamage, 0, $"Item '{item.name}' has negative Damage");
                    Assert.GreaterOrEqual(item.itemStats.baseDefense, 0, $"Item '{item.name}' has negative Defense");
                }
            }
        }
    }
}
