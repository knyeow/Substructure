using System;
using System.Collections.Generic;
using Substructure.Analytics;
using Substructure.Core.Events;
using Substructure.Core.Services;
using UnityEngine;

namespace Substructure.Monetization
{
    public interface IAdsService
    {
        bool IsRewardedReady(string placementId);
        bool IsInterstitialReady(string placementId);
        void ShowRewarded(string placementId, Action<bool> completed);
        void ShowInterstitial(string placementId);
        void ShowBanner(string placementId);
        void HideBanner();
    }

    public sealed class MockAdsService : GameServiceBase, IAdsService
    {
        private readonly MonetizationConfig config;
        private IAnalyticsService analytics;
        private IEventBus eventBus;

        public MockAdsService(MonetizationConfig config)
        {
            this.config = config;
        }

        public override int Priority => -500;

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out analytics);
            registry.TryGet(out eventBus);
        }

        public bool IsRewardedReady(string placementId)
        {
            var placement = config != null ? config.FindPlacement(placementId) : null;
            return placement != null && placement.placementType == AdPlacementType.Rewarded && placement.readyByDefault;
        }

        public bool IsInterstitialReady(string placementId)
        {
            if (config != null && config.NoAdsPurchased)
            {
                return false;
            }

            var placement = config != null ? config.FindPlacement(placementId) : null;
            return placement != null && placement.placementType == AdPlacementType.Interstitial && placement.readyByDefault;
        }

        public void ShowRewarded(string placementId, Action<bool> completed)
        {
            var success = IsRewardedReady(placementId);
            analytics?.TrackEvent(success ? "ad_rewarded_completed" : "ad_rewarded_unavailable", new Dictionary<string, object>
            {
                { "placement", placementId },
                { "mock", true }
            });
            eventBus?.Publish(new AdEventSignal(placementId, "rewarded", success));
            completed?.Invoke(success);
        }

        public void ShowInterstitial(string placementId)
        {
            var success = IsInterstitialReady(placementId);
            analytics?.TrackEvent(success ? "ad_interstitial_shown" : "ad_interstitial_skipped", new Dictionary<string, object>
            {
                { "placement", placementId },
                { "mock", true }
            });
            eventBus?.Publish(new AdEventSignal(placementId, "interstitial", success));

            if (success)
            {
                Debug.Log($"[Ads:Mock] Interstitial shown: {placementId}");
            }
        }

        public void ShowBanner(string placementId)
        {
            analytics?.TrackEvent("ad_banner_show", new Dictionary<string, object>
            {
                { "placement", placementId },
                { "mock", true }
            });
        }

        public void HideBanner()
        {
            analytics?.TrackEvent("ad_banner_hide");
        }
    }
}
