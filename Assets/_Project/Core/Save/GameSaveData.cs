using System;
using System.Collections.Generic;
using UnityEngine;

namespace Substructure.Core.Save
{
    [Serializable]
    public sealed class GameSaveData
    {
        public int version = 1;
        public string playerId = Guid.NewGuid().ToString("N");
        public string languageCode = "en";
        public bool privacyConsentGiven;
        public int rewardClaims;
        public long createdAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        public long lastSaveUnix;
        public AudioSaveData audio = new AudioSaveData();
        public List<CurrencySaveEntry> currencies = new List<CurrencySaveEntry>();
        public List<ItemUnlockSaveEntry> unlockedItems = new List<ItemUnlockSaveEntry>();
        public List<string> completedScenarioIds = new List<string>();

        public int GetCurrency(string currencyId)
        {
            var entry = currencies.Find(item => item.currencyId == currencyId);
            return entry != null ? entry.amount : 0;
        }

        public void SetCurrency(string currencyId, int amount)
        {
            var entry = currencies.Find(item => item.currencyId == currencyId);
            if (entry == null)
            {
                entry = new CurrencySaveEntry { currencyId = currencyId };
                currencies.Add(entry);
            }

            entry.amount = Mathf.Max(0, amount);
        }

        public bool IsUnlocked(string itemId)
        {
            return unlockedItems.Exists(item => item.itemId == itemId && item.unlocked);
        }

        public void SetUnlocked(string itemId, bool unlocked)
        {
            var entry = unlockedItems.Find(item => item.itemId == itemId);
            if (entry == null)
            {
                entry = new ItemUnlockSaveEntry { itemId = itemId };
                unlockedItems.Add(entry);
            }

            entry.unlocked = unlocked;
            entry.unlockedAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }
    }

    [Serializable]
    public sealed class CurrencySaveEntry
    {
        public string currencyId;
        public int amount;
    }

    [Serializable]
    public sealed class ItemUnlockSaveEntry
    {
        public string itemId;
        public bool unlocked;
        public long unlockedAtUnix;
    }

    [Serializable]
    public sealed class AudioSaveData
    {
        public bool muted;
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float musicVolume = 0.8f;
        [Range(0f, 1f)] public float sfxVolume = 0.9f;
        [Range(0f, 1f)] public float uiVolume = 0.9f;
        [Range(0f, 1f)] public float ambienceVolume = 0.8f;
    }
}
