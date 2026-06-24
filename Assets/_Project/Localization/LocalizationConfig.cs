using System;
using System.Collections.Generic;
using Substructure.Core.Config;
using UnityEngine;

namespace Substructure.Localization
{
    [Serializable]
    public sealed class LocalizationEntry
    {
        public string key;
        [TextArea] public string english;
        [TextArea] public string turkish;
        public List<LocalizedValue> extraValues = new List<LocalizedValue>();

        public string GetValue(string languageCode)
        {
            if (languageCode == "tr")
            {
                return string.IsNullOrEmpty(turkish) ? english : turkish;
            }

            if (languageCode == "en")
            {
                return english;
            }

            var extra = extraValues.Find(value => value.languageCode == languageCode);
            return extra != null && !string.IsNullOrEmpty(extra.value) ? extra.value : english;
        }
    }

    [Serializable]
    public sealed class LocalizedValue
    {
        public string languageCode;
        [TextArea] public string value;
    }

    [CreateAssetMenu(menuName = "Substructure/Localization/Localization Config", fileName = "LocalizationConfig")]
    public sealed class LocalizationConfig : BaseConfigSO
    {
        [SerializeField] private string defaultLanguage = "en";
        [SerializeField] private List<string> supportedLanguages = new List<string> { "en", "tr" };
        [SerializeField] private List<LocalizationEntry> entries = new List<LocalizationEntry>();

        public string DefaultLanguage => string.IsNullOrWhiteSpace(defaultLanguage) ? "en" : defaultLanguage;
        public IReadOnlyList<string> SupportedLanguages => supportedLanguages;
        public IReadOnlyList<LocalizationEntry> Entries => entries;

        public void EnsureDefaults()
        {
            SetIdentity("localization-config", 1);
            Add("app.title", "Core Infrastructure Sample", "Core Altyapi Ornegi");
            Add("loading.message", "Preparing systems...", "Sistemler hazirlaniyor...");
            Add("menu.start", "Start Sample Loop", "Ornek Loop Baslat");
            Add("menu.settings", "Settings", "Ayarlar");
            Add("menu.subtitle", "Reusable game foundation", "Yeniden kullanilabilir oyun temeli");
            Add("gameplay.title", "Sample Gameplay Loop", "Ornek Oynanis Dongusu");
            Add("gameplay.earn", "Earn Coins", "Coin Kazan");
            Add("gameplay.spend", "Spend Coins", "Coin Harca");
            Add("gameplay.reward", "Claim Reward", "Odul Al");
            Add("gameplay.shop", "Unlock Demo Skin", "Demo Skin Ac");
            Add("gameplay.rewarded", "Watch Rewarded Ad", "Odullu Reklam Izle");
            Add("gameplay.interstitial", "Show Interstitial", "Gecis Reklami Goster");
            Add("gameplay.remote", "Refresh Remote Config", "Remote Config Yenile");
            Add("gameplay.scenario", "Run Scenario Test", "Senaryo Testi Calistir");
            Add("gameplay.back", "Back to Menu", "Menuye Don");
            Add("currency.coins", "Coins: {0}", "Coin: {0}");
            Add("item.demo_skin", "Demo Skin", "Demo Skin");
            Add("settings.title", "Settings", "Ayarlar");
            Add("settings.music", "Music", "Muzik");
            Add("settings.sfx", "SFX", "Efekt");
            Add("settings.mute", "Mute", "Sessiz");
            Add("settings.language", "Language", "Dil");
            Add("settings.close", "Close", "Kapat");
            Add("debug.title", "Debug Panel", "Debug Panel");
            Add("debug.add.currency", "+500 Coins", "+500 Coin");
            Add("debug.remove.currency", "-100 Coins", "-100 Coin");
            Add("debug.reset.save", "Reset Save", "Save Sifirla");
            Add("debug.remote.refresh", "Refresh Config", "Config Yenile");
            Add("debug.toggle", "Debug", "Debug");
            Add("toast.saved", "Saved", "Kaydedildi");
            Add("toast.reward.claimed", "Reward claimed", "Odul alindi");
            Add("toast.not.enough.currency", "Not enough coins", "Yeterli coin yok");
            Add("toast.item.unlocked", "Item unlocked", "Item acildi");
            Add("toast.remote.refreshed", "Remote config refreshed", "Remote config yenilendi");
            Add("toast.scenario.done", "Scenario test completed", "Senaryo testi tamamlandi");
        }

        public LocalizationEntry Find(string key)
        {
            return entries.Find(entry => entry.key == key);
        }

        private void Add(string key, string english, string turkish)
        {
            if (entries.Exists(entry => entry.key == key))
            {
                return;
            }

            entries.Add(new LocalizationEntry
            {
                key = key,
                english = english,
                turkish = turkish
            });
        }
    }
}
