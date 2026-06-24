using System;
using System.Collections.Generic;
using Substructure.Core.Config;
using UnityEngine;

namespace Substructure.Monetization
{
    public enum AdPlacementType
    {
        Rewarded,
        Interstitial,
        Banner
    }

    [Serializable]
    public sealed class AdPlacementDefinition
    {
        public string placementId;
        public AdPlacementType placementType;
        public bool readyByDefault = true;
        public int rewardCoins;
    }

    [CreateAssetMenu(menuName = "Substructure/Monetization/Monetization Config", fileName = "MonetizationConfig")]
    public sealed class MonetizationConfig : BaseConfigSO
    {
        [SerializeField] private bool testMode = true;
        [SerializeField] private bool noAdsPurchased;
        [SerializeField] private List<AdPlacementDefinition> placements = new List<AdPlacementDefinition>();

        public bool TestMode => testMode;
        public bool NoAdsPurchased => noAdsPurchased;
        public IReadOnlyList<AdPlacementDefinition> Placements => placements;

        public void EnsureDefaults()
        {
            SetIdentity("monetization-config", 1);
            Add("rewarded_demo", AdPlacementType.Rewarded, true, 50);
            Add("interstitial_demo", AdPlacementType.Interstitial, true, 0);
            Add("banner_demo", AdPlacementType.Banner, false, 0);
        }

        public AdPlacementDefinition FindPlacement(string placementId)
        {
            return placements.Find(item => item.placementId == placementId);
        }

        private void Add(string placementId, AdPlacementType type, bool ready, int rewardCoins)
        {
            if (placements.Exists(item => item.placementId == placementId))
            {
                return;
            }

            placements.Add(new AdPlacementDefinition
            {
                placementId = placementId,
                placementType = type,
                readyByDefault = ready,
                rewardCoins = rewardCoins
            });
        }
    }
}
