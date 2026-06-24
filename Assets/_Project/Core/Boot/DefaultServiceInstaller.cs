using Substructure.Analytics;
using Substructure.Audio;
using Substructure.Core.Config;
using Substructure.Core.Events;
using Substructure.Core.Platform;
using Substructure.Core.Save;
using Substructure.Core.Services;
using Substructure.Core.State;
using Substructure.Game.Economy;
using Substructure.Localization;
using Substructure.Monetization;
using UnityEngine;

namespace Substructure.Core.Boot
{
    [CreateAssetMenu(menuName = "Substructure/Core/Default Service Installer", fileName = "DefaultServiceInstaller")]
    public sealed class DefaultServiceInstaller : ServiceInstallerSO
    {
        public override void Install(ServiceRegistry registry, GameInfrastructureConfig config)
        {
            if (registry == null)
            {
                throw new System.ArgumentNullException(nameof(registry));
            }

            if (!registry.Contains<IEventBus>())
            {
                registry.Register<IEventBus>(new EventBus());
            }

            if (!registry.Contains<IFlowStateService>())
            {
                registry.Register<IFlowStateService>(new FlowStateService());
            }

            if (!registry.Contains<ISaveService>())
            {
                registry.Register<ISaveService>(new LocalSaveService(config != null ? config.SaveConfig : null));
            }

            if (!registry.Contains<IPlatformService>())
            {
                registry.Register<IPlatformService>(new MockPlatformService(config != null ? config.PlatformConfig : null));
            }

            if (!registry.Contains<IRemoteConfigService>())
            {
                registry.Register<IRemoteConfigService>(new MockRemoteConfigService(config != null ? config.RemoteConfig : null));
            }

            if (!registry.Contains<ILocalizationService>())
            {
                registry.Register<ILocalizationService>(new LocalizationService(config != null ? config.LocalizationConfig : null));
            }

            if (!registry.Contains<IAnalyticsService>())
            {
                registry.Register<IAnalyticsService>(new MockAnalyticsService(config != null ? config.AnalyticsConfig : null));
            }

            if (!registry.Contains<IAdsService>())
            {
                registry.Register<IAdsService>(new MockAdsService(config != null ? config.MonetizationConfig : null));
            }

            if (!registry.Contains<IAudioService>())
            {
                registry.Register<IAudioService>(new AudioService(config != null ? config.AudioConfig : null));
            }

            if (!registry.Contains<ICurrencyService>())
            {
                registry.Register<ICurrencyService>(new CurrencyService(
                    config != null ? config.EconomyConfig : null,
                    config));
            }

            if (!registry.Contains<IInventoryService>())
            {
                registry.Register<IInventoryService>(new InventoryService(config != null ? config.ItemCatalogConfig : null));
            }

            if (!registry.Contains<IRewardService>())
            {
                registry.Register<IRewardService>(new RewardService(config != null ? config.EconomyConfig : null));
            }

            if (!registry.Contains<IShopService>())
            {
                registry.Register<IShopService>(new ShopService(config != null ? config.ItemCatalogConfig : null));
            }
        }
    }
}
