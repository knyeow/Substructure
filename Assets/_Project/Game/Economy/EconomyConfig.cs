using System;
using System.Collections.Generic;
using Substructure.Core.Config;
using UnityEngine;

namespace Substructure.Game.Economy
{
    [Serializable]
    public sealed class CurrencyDefinition
    {
        public string currencyId;
        public string localizationKey;
        public int startingAmount;
    }

    [Serializable]
    public sealed class RewardDefinition
    {
        public string rewardId;
        public string currencyId;
        public int amount;
        public bool oncePerSession;
    }

    [CreateAssetMenu(menuName = "Substructure/Economy/Economy Config", fileName = "EconomyConfig")]
    public sealed class EconomyConfig : BaseConfigSO
    {
        [SerializeField] private List<CurrencyDefinition> currencies = new List<CurrencyDefinition>();
        [SerializeField] private List<RewardDefinition> rewards = new List<RewardDefinition>();

        public IReadOnlyList<CurrencyDefinition> Currencies => currencies;
        public IReadOnlyList<RewardDefinition> Rewards => rewards;

        public void EnsureDefaults()
        {
            SetIdentity("economy-config", 1);
            AddCurrency("coins", "currency.coins", 250);
            AddReward("daily_demo_reward", "coins", 100, false);
            AddReward("rewarded_ad_demo", "coins", 50, false);
        }

        public CurrencyDefinition FindCurrency(string currencyId)
        {
            return currencies.Find(item => item.currencyId == currencyId);
        }

        public RewardDefinition FindReward(string rewardId)
        {
            return rewards.Find(item => item.rewardId == rewardId);
        }

        private void AddCurrency(string currencyId, string localizationKey, int startingAmount)
        {
            if (currencies.Exists(item => item.currencyId == currencyId))
            {
                return;
            }

            currencies.Add(new CurrencyDefinition
            {
                currencyId = currencyId,
                localizationKey = localizationKey,
                startingAmount = startingAmount
            });
        }

        private void AddReward(string rewardId, string currencyId, int amount, bool oncePerSession)
        {
            if (rewards.Exists(item => item.rewardId == rewardId))
            {
                return;
            }

            rewards.Add(new RewardDefinition
            {
                rewardId = rewardId,
                currencyId = currencyId,
                amount = amount,
                oncePerSession = oncePerSession
            });
        }
    }
}
