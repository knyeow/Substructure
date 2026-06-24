using Substructure.Analytics;
using Substructure.Core.Config;
using Substructure.Core.Platform;
using Substructure.Core.Save;
using Substructure.Core.Services;
using Substructure.Game.Economy;
using Substructure.Monetization;
using Substructure.UI.Components;
using UnityEngine;

namespace Substructure.Game.Sample
{
    public sealed class GameScenarioTester : MonoBehaviour
    {
        public void RunScenario()
        {
            if (!ServiceRegistryLocator.HasCurrent)
            {
                Debug.LogWarning("[ScenarioTester] Service registry is not ready.");
                return;
            }

            var registry = ServiceRegistryLocator.Current;
            registry.TryGet<ICurrencyService>(out var currency);
            registry.TryGet<IRewardService>(out var rewards);
            registry.TryGet<IAdsService>(out var ads);
            registry.TryGet<IRemoteConfigService>(out var remote);
            registry.TryGet<IPlatformService>(out var platform);
            registry.TryGet<IAnalyticsService>(out var analytics);
            registry.TryGet<ISaveService>(out var save);
            registry.TryGet<ToastView>(out var toast);

            analytics?.TrackEvent("scenario_test_start");
            currency?.Add("coins", 10, "scenario-test");
            currency?.Spend("coins", 5, "scenario-test");
            rewards?.Claim("daily_demo_reward");
            ads?.ShowRewarded("rewarded_demo", completed =>
            {
                if (completed)
                {
                    rewards?.Claim("rewarded_ad_demo");
                }
            });
            remote?.SetMockOverride("economy.coin_multiplier", "2");
            platform?.SetPrivacyConsent(true);
            save?.Save("scenario-test");
            analytics?.TrackEvent("scenario_test_complete");
            toast?.ShowKey("toast.scenario.done");
        }
    }
}
