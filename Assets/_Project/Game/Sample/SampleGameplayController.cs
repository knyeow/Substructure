using System;
using System.Collections.Generic;
using Substructure.Analytics;
using Substructure.Audio;
using Substructure.Core.Config;
using Substructure.Core.Events;
using Substructure.Core.Platform;
using Substructure.Core.Services;
using Substructure.Core.State;
using Substructure.Game.Economy;
using Substructure.Localization;
using Substructure.Monetization;
using Substructure.UI.Components;
using Substructure.UI.Navigation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Substructure.Game.Sample
{
    public sealed class SampleGameplayController : MonoBehaviour
    {
        [SerializeField] private TMP_Text currencyLabel;
        [SerializeField] private TMP_Text statusLabel;
        [SerializeField] private TMP_Text platformLabel;
        [SerializeField] private TMP_Text remoteLabel;
        [SerializeField] private Button earnButton;
        [SerializeField] private Button spendButton;
        [SerializeField] private Button rewardButton;
        [SerializeField] private Button shopButton;
        [SerializeField] private Button rewardedAdButton;
        [SerializeField] private Button interstitialAdButton;
        [SerializeField] private Button remoteConfigButton;
        [SerializeField] private Button scenarioButton;
        [SerializeField] private Button backButton;
        [SerializeField] private GameScenarioTester scenarioTester;

        private readonly List<IDisposable> subscriptions = new List<IDisposable>();
        private ScreenManager screenManager;
        private IFlowStateService flowState;
        private ICurrencyService currencyService;
        private IRewardService rewardService;
        private IShopService shopService;
        private IInventoryService inventoryService;
        private IAdsService adsService;
        private IRemoteConfigService remoteConfig;
        private ILocalizationService localization;
        private IAnalyticsService analytics;
        private IPlatformService platformService;
        private IAudioService audioService;
        private ToastView toast;

        private void Start()
        {
            if (!ServiceRegistryLocator.HasCurrent)
            {
                return;
            }

            var registry = ServiceRegistryLocator.Current;
            registry.TryGet(out screenManager);
            registry.TryGet(out flowState);
            registry.TryGet(out currencyService);
            registry.TryGet(out rewardService);
            registry.TryGet(out shopService);
            registry.TryGet(out inventoryService);
            registry.TryGet(out adsService);
            registry.TryGet(out remoteConfig);
            registry.TryGet(out localization);
            registry.TryGet(out analytics);
            registry.TryGet(out platformService);
            registry.TryGet(out audioService);
            registry.TryGet(out toast);

            earnButton?.onClick.AddListener(EarnCoins);
            spendButton?.onClick.AddListener(SpendCoins);
            rewardButton?.onClick.AddListener(ClaimReward);
            shopButton?.onClick.AddListener(PurchaseDemoSkin);
            rewardedAdButton?.onClick.AddListener(ShowRewardedAd);
            interstitialAdButton?.onClick.AddListener(ShowInterstitialAd);
            remoteConfigButton?.onClick.AddListener(RefreshRemoteConfig);
            scenarioButton?.onClick.AddListener(RunScenario);
            backButton?.onClick.AddListener(BackToMenu);

            if (registry.TryGet<IEventBus>(out var eventBus))
            {
                subscriptions.Add(eventBus.Subscribe<CurrencyChangedSignal>(_ => Refresh()));
                subscriptions.Add(eventBus.Subscribe<LanguageChangedSignal>(_ => Refresh()));
                subscriptions.Add(eventBus.Subscribe<RemoteConfigRefreshedSignal>(_ => Refresh()));
            }

            Refresh();
        }

        private void OnDestroy()
        {
            earnButton?.onClick.RemoveListener(EarnCoins);
            spendButton?.onClick.RemoveListener(SpendCoins);
            rewardButton?.onClick.RemoveListener(ClaimReward);
            shopButton?.onClick.RemoveListener(PurchaseDemoSkin);
            rewardedAdButton?.onClick.RemoveListener(ShowRewardedAd);
            interstitialAdButton?.onClick.RemoveListener(ShowInterstitialAd);
            remoteConfigButton?.onClick.RemoveListener(RefreshRemoteConfig);
            scenarioButton?.onClick.RemoveListener(RunScenario);
            backButton?.onClick.RemoveListener(BackToMenu);

            foreach (var subscription in subscriptions)
            {
                subscription.Dispose();
            }

            subscriptions.Clear();
        }

        public void Refresh()
        {
            var coins = currencyService?.GetBalance("coins") ?? 0;
            if (currencyLabel != null)
            {
                currencyLabel.text = localization != null ? localization.Format("currency.coins", coins) : $"Coins: {coins}";
            }

            if (platformLabel != null && platformService != null)
            {
                platformLabel.text = $"Platform: {platformService.PlatformFamily} / Store: {platformService.StoreName}";
            }

            if (remoteLabel != null && remoteConfig != null)
            {
                remoteLabel.text = $"Coin Multiplier: {remoteConfig.GetFloat("economy.coin_multiplier", 1f):0.##}";
            }

            if (statusLabel != null)
            {
                var unlocked = inventoryService != null && inventoryService.IsUnlocked("demo_skin");
                statusLabel.text = unlocked ? "Demo skin unlocked" : "Demo skin locked";
            }
        }

        private void EarnCoins()
        {
            audioService?.Play("ui_click");
            currencyService?.Add("coins", 25, "sample-earn");
            toast?.ShowKey("toast.saved");
            Refresh();
        }

        private void SpendCoins()
        {
            audioService?.Play("ui_click");
            var spent = currencyService != null && currencyService.Spend("coins", 25, "sample-spend");
            toast?.ShowKey(spent ? "toast.saved" : "toast.not.enough.currency");
            Refresh();
        }

        private void ClaimReward()
        {
            audioService?.Play("ui_click");
            if (rewardService != null && rewardService.Claim("daily_demo_reward"))
            {
                toast?.ShowKey("toast.reward.claimed");
            }

            Refresh();
        }

        private void PurchaseDemoSkin()
        {
            audioService?.Play("ui_click");
            var purchased = shopService != null && shopService.Purchase("demo_skin");
            toast?.ShowKey(purchased ? "toast.item.unlocked" : "toast.not.enough.currency");
            Refresh();
        }

        private void ShowRewardedAd()
        {
            audioService?.Play("ui_click");
            adsService?.ShowRewarded("rewarded_demo", completed =>
            {
                if (completed)
                {
                    rewardService?.Claim("rewarded_ad_demo");
                    toast?.ShowKey("toast.reward.claimed");
                    Refresh();
                }
            });
        }

        private void ShowInterstitialAd()
        {
            audioService?.Play("ui_click");
            adsService?.ShowInterstitial("interstitial_demo");
        }

        private void RefreshRemoteConfig()
        {
            audioService?.Play("ui_click");
            remoteConfig?.Refresh();
            analytics?.TrackEvent("remote_config_refresh");
            toast?.ShowKey("toast.remote.refreshed");
            Refresh();
        }

        private void RunScenario()
        {
            audioService?.Play("ui_click");
            scenarioTester?.RunScenario();
        }

        private void BackToMenu()
        {
            audioService?.Play("ui_click");
            analytics?.TrackEvent("game_loop_end");
            flowState?.ChangeState(AppFlowStates.MainMenu);
            screenManager?.Show("main-menu");
        }

        public void SetReferences(
            TMP_Text currency,
            TMP_Text status,
            TMP_Text platform,
            TMP_Text remote,
            Button earn,
            Button spend,
            Button reward,
            Button shop,
            Button rewarded,
            Button interstitial,
            Button remoteRefresh,
            Button scenario,
            Button back,
            GameScenarioTester tester)
        {
            currencyLabel = currency;
            statusLabel = status;
            platformLabel = platform;
            remoteLabel = remote;
            earnButton = earn;
            spendButton = spend;
            rewardButton = reward;
            shopButton = shop;
            rewardedAdButton = rewarded;
            interstitialAdButton = interstitial;
            remoteConfigButton = remoteRefresh;
            scenarioButton = scenario;
            backButton = back;
            scenarioTester = tester;
        }
    }
}
