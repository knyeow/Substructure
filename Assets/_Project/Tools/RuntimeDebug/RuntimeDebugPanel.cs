using System.Text;
using Substructure.Analytics;
using Substructure.Core.Config;
using Substructure.Core.Save;
using Substructure.Core.Services;
using Substructure.Game.Economy;
using Substructure.Monetization;
using Substructure.UI.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Substructure.Tools.RuntimeDebug
{
    public sealed class RuntimeDebugPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Button toggleButton;
        [SerializeField] private Button addCurrencyButton;
        [SerializeField] private Button removeCurrencyButton;
        [SerializeField] private Button resetSaveButton;
        [SerializeField] private Button refreshConfigButton;
        [SerializeField] private Button rewardedAdButton;
        [SerializeField] private Button interstitialAdButton;
        [SerializeField] private TMP_Text analyticsLabel;
        [SerializeField] private TMP_Text savePathLabel;

        private ICurrencyService currencyService;
        private ISaveService saveService;
        private IRemoteConfigService remoteConfig;
        private IAdsService adsService;
        private IRewardService rewardService;
        private IAnalyticsService analytics;
        private ToastView toast;

        private void Start()
        {
            if (!ServiceRegistryLocator.HasCurrent)
            {
                return;
            }

            var registry = ServiceRegistryLocator.Current;
            registry.TryGet(out currencyService);
            registry.TryGet(out saveService);
            registry.TryGet(out remoteConfig);
            registry.TryGet(out adsService);
            registry.TryGet(out rewardService);
            registry.TryGet(out analytics);
            registry.TryGet(out toast);

            toggleButton?.onClick.AddListener(TogglePanel);
            addCurrencyButton?.onClick.AddListener(AddCurrency);
            removeCurrencyButton?.onClick.AddListener(RemoveCurrency);
            resetSaveButton?.onClick.AddListener(ResetSave);
            refreshConfigButton?.onClick.AddListener(RefreshConfig);
            rewardedAdButton?.onClick.AddListener(ShowRewarded);
            interstitialAdButton?.onClick.AddListener(ShowInterstitial);

            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }

            RefreshLabels();
        }

        private void Update()
        {
            if (panelRoot != null && panelRoot.activeSelf)
            {
                RefreshLabels();
            }
        }

        private void OnDestroy()
        {
            toggleButton?.onClick.RemoveListener(TogglePanel);
            addCurrencyButton?.onClick.RemoveListener(AddCurrency);
            removeCurrencyButton?.onClick.RemoveListener(RemoveCurrency);
            resetSaveButton?.onClick.RemoveListener(ResetSave);
            refreshConfigButton?.onClick.RemoveListener(RefreshConfig);
            rewardedAdButton?.onClick.RemoveListener(ShowRewarded);
            interstitialAdButton?.onClick.RemoveListener(ShowInterstitial);
        }

        private void TogglePanel()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(!panelRoot.activeSelf);
            }
        }

        private void AddCurrency()
        {
            currencyService?.Add("coins", 500, "debug-add");
            toast?.Show("+500 coins");
        }

        private void RemoveCurrency()
        {
            var spent = currencyService != null && currencyService.Spend("coins", 100, "debug-remove");
            toast?.Show(spent ? "-100 coins" : "Not enough coins");
        }

        private void ResetSave()
        {
            saveService?.ResetSave();
            currencyService?.Add("coins", 250, "debug-reset-seed");
            toast?.ShowKey("toast.saved");
        }

        private void RefreshConfig()
        {
            remoteConfig?.Refresh();
            analytics?.TrackEvent("remote_config_refresh");
            toast?.ShowKey("toast.remote.refreshed");
        }

        private void ShowRewarded()
        {
            adsService?.ShowRewarded("rewarded_demo", completed =>
            {
                if (completed)
                {
                    rewardService?.Claim("rewarded_ad_demo");
                    toast?.ShowKey("toast.reward.claimed");
                }
            });
        }

        private void ShowInterstitial()
        {
            adsService?.ShowInterstitial("interstitial_demo");
        }

        private void RefreshLabels()
        {
            if (savePathLabel != null && saveService != null)
            {
                savePathLabel.text = saveService.SavePath;
            }

            if (analyticsLabel == null || analytics == null)
            {
                return;
            }

            var builder = new StringBuilder();
            foreach (var entry in analytics.RecentEvents)
            {
                builder.AppendLine(entry);
            }

            analyticsLabel.text = builder.ToString();
        }

        public void SetReferences(
            GameObject root,
            Button toggle,
            Button add,
            Button remove,
            Button reset,
            Button refresh,
            Button rewarded,
            Button interstitial,
            TMP_Text events,
            TMP_Text savePath)
        {
            panelRoot = root;
            toggleButton = toggle;
            addCurrencyButton = add;
            removeCurrencyButton = remove;
            resetSaveButton = reset;
            refreshConfigButton = refresh;
            rewardedAdButton = rewarded;
            interstitialAdButton = interstitial;
            analyticsLabel = events;
            savePathLabel = savePath;
        }
    }
}
