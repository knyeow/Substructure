using System;
using System.Collections.Generic;
using Substructure.Core.Config;
using UnityEngine;

namespace Substructure.Game.Inventory
{
    [Serializable]
    public sealed class ItemDefinition
    {
        public string itemId;
        public string localizationKey;
        public string priceCurrencyId = "coins";
        public int price = 150;
        public bool defaultUnlocked;
    }

    [CreateAssetMenu(menuName = "Substructure/Inventory/Item Catalog Config", fileName = "ItemCatalogConfig")]
    public sealed class ItemCatalogConfig : BaseConfigSO
    {
        [SerializeField] private List<ItemDefinition> items = new List<ItemDefinition>();

        public IReadOnlyList<ItemDefinition> Items => items;

        public void EnsureDefaults()
        {
            SetIdentity("item-catalog", 1);
            Add("demo_skin", "item.demo_skin", "coins", 150, false);
        }

        public ItemDefinition FindItem(string itemId)
        {
            return items.Find(item => item.itemId == itemId);
        }

        private void Add(string itemId, string localizationKey, string priceCurrencyId, int price, bool defaultUnlocked)
        {
            if (items.Exists(item => item.itemId == itemId))
            {
                return;
            }

            items.Add(new ItemDefinition
            {
                itemId = itemId,
                localizationKey = localizationKey,
                priceCurrencyId = priceCurrencyId,
                price = price,
                defaultUnlocked = defaultUnlocked
            });
        }
    }
}
