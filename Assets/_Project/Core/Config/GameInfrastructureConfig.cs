using Substructure.Analytics;
using Substructure.Audio;
using Substructure.Core.Platform;
using Substructure.Core.Save;
using Substructure.Game.Economy;
using Substructure.Game.Inventory;
using Substructure.Localization;
using Substructure.Monetization;
using UnityEngine;

namespace Substructure.Core.Config
{
    [CreateAssetMenu(menuName = "Substructure/Core/Game Infrastructure Config", fileName = "GameInfrastructureConfig")]
    public sealed class GameInfrastructureConfig : BaseConfigSO
    {
        [SerializeField] private SaveConfig saveConfig;
        [SerializeField] private RemoteConfigConfig remoteConfig;
        [SerializeField] private LocalizationConfig localizationConfig;
        [SerializeField] private AudioConfig audioConfig;
        [SerializeField] private AnalyticsConfig analyticsConfig;
        [SerializeField] private MonetizationConfig monetizationConfig;
        [SerializeField] private PlatformConfig platformConfig;
        [SerializeField] private EconomyConfig economyConfig;
        [SerializeField] private ItemCatalogConfig itemCatalogConfig;
        [SerializeField] private float simulatedBootDelaySeconds = 0.75f;
        [SerializeField] private bool initializeSampleOnBoot = true;

        public SaveConfig SaveConfig => saveConfig;
        public RemoteConfigConfig RemoteConfig => remoteConfig;
        public LocalizationConfig LocalizationConfig => localizationConfig;
        public AudioConfig AudioConfig => audioConfig;
        public AnalyticsConfig AnalyticsConfig => analyticsConfig;
        public MonetizationConfig MonetizationConfig => monetizationConfig;
        public PlatformConfig PlatformConfig => platformConfig;
        public EconomyConfig EconomyConfig => economyConfig;
        public ItemCatalogConfig ItemCatalogConfig => itemCatalogConfig;
        public float SimulatedBootDelaySeconds => Mathf.Max(0f, simulatedBootDelaySeconds);
        public bool InitializeSampleOnBoot => initializeSampleOnBoot;

        public void SetReferences(
            SaveConfig save,
            RemoteConfigConfig remote,
            LocalizationConfig localization,
            AudioConfig audio,
            AnalyticsConfig analytics,
            MonetizationConfig monetization,
            PlatformConfig platform,
            EconomyConfig economy,
            ItemCatalogConfig itemCatalog)
        {
            saveConfig = saveConfig != null ? saveConfig : save;
            remoteConfig = remoteConfig != null ? remoteConfig : remote;
            localizationConfig = localizationConfig != null ? localizationConfig : localization;
            audioConfig = audioConfig != null ? audioConfig : audio;
            analyticsConfig = analyticsConfig != null ? analyticsConfig : analytics;
            monetizationConfig = monetizationConfig != null ? monetizationConfig : monetization;
            platformConfig = platformConfig != null ? platformConfig : platform;
            economyConfig = economyConfig != null ? economyConfig : economy;
            itemCatalogConfig = itemCatalogConfig != null ? itemCatalogConfig : itemCatalog;
        }
    }
}
