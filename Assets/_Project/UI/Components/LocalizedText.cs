using System;
using Substructure.Core.Events;
using Substructure.Core.Services;
using Substructure.Localization;
using TMPro;
using UnityEngine;

namespace Substructure.UI.Components
{
    [RequireComponent(typeof(TMP_Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string localizationKey;
        [SerializeField] private TMP_Text target;

        private IDisposable subscription;

        private void Reset()
        {
            target = GetComponent<TMP_Text>();
        }

        private void OnEnable()
        {
            if (target == null)
            {
                target = GetComponent<TMP_Text>();
            }

            TrySubscribe();
            Refresh();
        }

        private void Start()
        {
            TrySubscribe();
            Refresh();
        }

        private void OnDisable()
        {
            subscription?.Dispose();
            subscription = null;
        }

        public void SetKey(string key)
        {
            localizationKey = key;
            Refresh();
        }

        public void Refresh()
        {
            if (target == null)
            {
                return;
            }

            if (!ServiceRegistryLocator.HasCurrent ||
                !ServiceRegistryLocator.Current.TryGet<ILocalizationService>(out var localization))
            {
                target.text = localizationKey;
                return;
            }

            target.text = localization.Localize(localizationKey);
        }

        private void TrySubscribe()
        {
            if (subscription != null || !ServiceRegistryLocator.HasCurrent)
            {
                return;
            }

            if (ServiceRegistryLocator.Current.TryGet<IEventBus>(out var eventBus))
            {
                subscription = eventBus.Subscribe<LanguageChangedSignal>(_ => Refresh());
            }
        }
    }
}
