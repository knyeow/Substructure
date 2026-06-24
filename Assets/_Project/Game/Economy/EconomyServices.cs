using System.Collections.Generic;
using Substructure.Analytics;
using Substructure.Audio;
using Substructure.Core.Config;
using Substructure.Core.Events;
using Substructure.Core.Save;
using Substructure.Core.Services;
using Substructure.Game.Inventory;

namespace Substructure.Game.Economy
{
    public interface ICurrencyService
    {
        int GetBalance(string currencyId);
        void Add(string currencyId, int amount, string reason);
        bool Spend(string currencyId, int amount, string reason);
    }

    public interface IRewardService
    {
        bool Claim(string rewardId);
    }

    public interface IInventoryService
    {
        bool IsUnlocked(string itemId);
        void Unlock(string itemId, string reason);
    }

    public interface IShopService
    {
        bool Purchase(string itemId);
    }

    public sealed class CurrencyService : GameServiceBase, ICurrencyService
    {
        private readonly EconomyConfig config;
        private readonly GameInfrastructureConfig infrastructureConfig;
        private ISaveService saveService;
        private IEventBus eventBus;
        private IAnalyticsService analytics;
        private IRemoteConfigService remoteConfig;

        public CurrencyService(EconomyConfig config, GameInfrastructureConfig infrastructureConfig)
        {
            this.config = config;
            this.infrastructureConfig = infrastructureConfig;
        }

        public override int Priority => -350;

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out saveService);
            registry.TryGet(out eventBus);
            registry.TryGet(out analytics);
            registry.TryGet(out remoteConfig);
            EnsureStartingCurrencies();
        }

        public int GetBalance(string currencyId)
        {
            return saveService?.Data.GetCurrency(currencyId) ?? 0;
        }

        public void Add(string currencyId, int amount, string reason)
        {
            if (saveService == null || amount <= 0)
            {
                return;
            }

            var multiplier = remoteConfig?.GetFloat("economy.coin_multiplier", 1f) ?? 1f;
            var finalAmount = currencyId == "coins" ? UnityEngine.Mathf.RoundToInt(amount * multiplier) : amount;
            var previous = GetBalance(currencyId);
            saveService.Data.SetCurrency(currencyId, previous + finalAmount);
            saveService.MarkDirty($"currency-add:{reason}");
            eventBus?.Publish(new CurrencyChangedSignal(currencyId, previous, GetBalance(currencyId), reason));
            analytics?.TrackEvent("economy_transaction", new Dictionary<string, object>
            {
                { "type", "source" },
                { "currency", currencyId },
                { "amount", finalAmount },
                { "reason", reason }
            });
        }

        public bool Spend(string currencyId, int amount, string reason)
        {
            if (saveService == null || amount <= 0)
            {
                return false;
            }

            var previous = GetBalance(currencyId);
            if (previous < amount)
            {
                return false;
            }

            saveService.Data.SetCurrency(currencyId, previous - amount);
            saveService.MarkDirty($"currency-spend:{reason}");
            eventBus?.Publish(new CurrencyChangedSignal(currencyId, previous, GetBalance(currencyId), reason));
            analytics?.TrackEvent("economy_transaction", new Dictionary<string, object>
            {
                { "type", "sink" },
                { "currency", currencyId },
                { "amount", amount },
                { "reason", reason }
            });
            return true;
        }

        private void EnsureStartingCurrencies()
        {
            if (saveService == null || config == null)
            {
                return;
            }

            foreach (var currency in config.Currencies)
            {
                var hasEntry = saveService.Data.currencies.Exists(entry => entry.currencyId == currency.currencyId);
                if (!hasEntry)
                {
                    saveService.Data.SetCurrency(currency.currencyId, currency.startingAmount);
                }
            }

            if (infrastructureConfig != null && infrastructureConfig.InitializeSampleOnBoot)
            {
                saveService.MarkDirty("starting-currencies");
            }
        }
    }

    public sealed class RewardService : GameServiceBase, IRewardService
    {
        private readonly EconomyConfig config;
        private ICurrencyService currencyService;
        private ISaveService saveService;
        private IAudioService audioService;

        public RewardService(EconomyConfig config)
        {
            this.config = config;
        }

        public override int Priority => -250;

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out currencyService);
            registry.TryGet(out saveService);
            registry.TryGet(out audioService);
        }

        public bool Claim(string rewardId)
        {
            var reward = config != null ? config.FindReward(rewardId) : null;
            if (reward == null || currencyService == null)
            {
                return false;
            }

            currencyService.Add(reward.currencyId, reward.amount, reward.rewardId);
            if (saveService != null)
            {
                saveService.Data.rewardClaims++;
                saveService.MarkDirty("reward-claim");
            }

            audioService?.Play("reward_claim");
            return true;
        }
    }

    public sealed class InventoryService : GameServiceBase, IInventoryService
    {
        private readonly ItemCatalogConfig config;
        private ISaveService saveService;

        public InventoryService(ItemCatalogConfig config)
        {
            this.config = config;
        }

        public override int Priority => -300;

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out saveService);
            EnsureDefaultUnlocks();
        }

        public bool IsUnlocked(string itemId)
        {
            return saveService?.Data.IsUnlocked(itemId) ?? false;
        }

        public void Unlock(string itemId, string reason)
        {
            if (saveService == null || string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            saveService.Data.SetUnlocked(itemId, true);
            saveService.MarkDirty($"item-unlock:{reason}");
        }

        private void EnsureDefaultUnlocks()
        {
            if (saveService == null || config == null)
            {
                return;
            }

            foreach (var item in config.Items)
            {
                if (item.defaultUnlocked && !saveService.Data.IsUnlocked(item.itemId))
                {
                    saveService.Data.SetUnlocked(item.itemId, true);
                }
            }
        }
    }

    public sealed class ShopService : GameServiceBase, IShopService
    {
        private readonly ItemCatalogConfig config;
        private ICurrencyService currencyService;
        private IInventoryService inventoryService;
        private IAudioService audioService;
        private IAnalyticsService analytics;

        public ShopService(ItemCatalogConfig config)
        {
            this.config = config;
        }

        public override int Priority => -200;

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out currencyService);
            registry.TryGet(out inventoryService);
            registry.TryGet(out audioService);
            registry.TryGet(out analytics);
        }

        public bool Purchase(string itemId)
        {
            if (inventoryService == null || currencyService == null || config == null)
            {
                return false;
            }

            if (inventoryService.IsUnlocked(itemId))
            {
                return true;
            }

            var item = config.FindItem(itemId);
            if (item == null)
            {
                return false;
            }

            if (!currencyService.Spend(item.priceCurrencyId, item.price, $"shop:{itemId}"))
            {
                return false;
            }

            inventoryService.Unlock(item.itemId, "shop");
            audioService?.Play("purchase_success");
            analytics?.TrackEvent("shop_purchase", new Dictionary<string, object>
            {
                { "item", item.itemId },
                { "price", item.price },
                { "currency", item.priceCurrencyId }
            });
            return true;
        }
    }
}
