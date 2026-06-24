using System;
using System.Collections.Generic;
using Substructure.Core.Events;
using Substructure.Core.Services;
using UnityEngine;

namespace Substructure.Core.Config
{
    public enum RemoteConfigValueType
    {
        String,
        Int,
        Float,
        Bool
    }

    [Serializable]
    public sealed class RemoteConfigEntry
    {
        public string key;
        public RemoteConfigValueType valueType;
        public string stringValue;
        public int intValue;
        public float floatValue;
        public bool boolValue;
        public string experimentId;
        public string variantId;
    }

    [CreateAssetMenu(menuName = "Substructure/Core/Remote Config", fileName = "RemoteConfig")]
    public sealed class RemoteConfigConfig : BaseConfigSO
    {
        [SerializeField] private List<RemoteConfigEntry> defaults = new List<RemoteConfigEntry>();

        public IReadOnlyList<RemoteConfigEntry> Defaults => defaults;

        public void EnsureDefaults()
        {
            SetIdentity("remote-config", 1);
            AddFloat("economy.coin_multiplier", 1f, "sample_ab", "control");
            AddBool("ads.interstitial_enabled", true, "sample_ab", "control");
            AddString("sample.welcome_variant", "A", "sample_ab", "A");
        }

        private void AddString(string key, string value, string experimentId, string variantId)
        {
            if (defaults.Exists(entry => entry.key == key))
            {
                return;
            }

            defaults.Add(new RemoteConfigEntry
            {
                key = key,
                valueType = RemoteConfigValueType.String,
                stringValue = value,
                experimentId = experimentId,
                variantId = variantId
            });
        }

        private void AddFloat(string key, float value, string experimentId, string variantId)
        {
            if (defaults.Exists(entry => entry.key == key))
            {
                return;
            }

            defaults.Add(new RemoteConfigEntry
            {
                key = key,
                valueType = RemoteConfigValueType.Float,
                floatValue = value,
                experimentId = experimentId,
                variantId = variantId
            });
        }

        private void AddBool(string key, bool value, string experimentId, string variantId)
        {
            if (defaults.Exists(entry => entry.key == key))
            {
                return;
            }

            defaults.Add(new RemoteConfigEntry
            {
                key = key,
                valueType = RemoteConfigValueType.Bool,
                boolValue = value,
                experimentId = experimentId,
                variantId = variantId
            });
        }
    }

    public interface IRemoteConfigService
    {
        DateTime LastRefreshUtc { get; }
        void Refresh();
        string GetString(string key, string fallback = "");
        int GetInt(string key, int fallback = 0);
        float GetFloat(string key, float fallback = 0f);
        bool GetBool(string key, bool fallback = false);
        void SetMockOverride(string key, string value);
    }

    public sealed class MockRemoteConfigService : GameServiceBase, IRemoteConfigService
    {
        private readonly RemoteConfigConfig config;
        private readonly Dictionary<string, RemoteConfigEntry> entries = new Dictionary<string, RemoteConfigEntry>();
        private readonly Dictionary<string, string> mockOverrides = new Dictionary<string, string>();
        private IEventBus eventBus;

        public MockRemoteConfigService(RemoteConfigConfig config)
        {
            this.config = config;
        }

        public override int Priority => -650;
        public DateTime LastRefreshUtc { get; private set; }

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out eventBus);
            entries.Clear();

            if (config != null)
            {
                foreach (var entry in config.Defaults)
                {
                    if (!string.IsNullOrWhiteSpace(entry.key))
                    {
                        entries[entry.key] = entry;
                    }
                }
            }

            Refresh();
        }

        public void Refresh()
        {
            LastRefreshUtc = DateTime.UtcNow;
            eventBus?.Publish(new RemoteConfigRefreshedSignal(LastRefreshUtc));
            Debug.Log("[Infrastructure] Mock remote config refreshed.");
        }

        public string GetString(string key, string fallback = "")
        {
            if (mockOverrides.TryGetValue(key, out var mock))
            {
                return mock;
            }

            return entries.TryGetValue(key, out var entry) ? entry.stringValue : fallback;
        }

        public int GetInt(string key, int fallback = 0)
        {
            if (mockOverrides.TryGetValue(key, out var mock) && int.TryParse(mock, out var parsed))
            {
                return parsed;
            }

            return entries.TryGetValue(key, out var entry) ? entry.intValue : fallback;
        }

        public float GetFloat(string key, float fallback = 0f)
        {
            if (mockOverrides.TryGetValue(key, out var mock) && float.TryParse(mock, out var parsed))
            {
                return parsed;
            }

            return entries.TryGetValue(key, out var entry) ? entry.floatValue : fallback;
        }

        public bool GetBool(string key, bool fallback = false)
        {
            if (mockOverrides.TryGetValue(key, out var mock) && bool.TryParse(mock, out var parsed))
            {
                return parsed;
            }

            return entries.TryGetValue(key, out var entry) ? entry.boolValue : fallback;
        }

        public void SetMockOverride(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return;
            }

            mockOverrides[key] = value;
            Refresh();
        }
    }
}
