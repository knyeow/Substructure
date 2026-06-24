using Substructure.Core.Events;
using Substructure.Core.Save;
using Substructure.Core.Services;
using UnityEngine;

namespace Substructure.Localization
{
    public interface ILocalizationService
    {
        string CurrentLanguage { get; }
        string Localize(string key);
        string Format(string key, params object[] args);
        void SetLanguage(string languageCode);
    }

    public sealed class LocalizationService : GameServiceBase, ILocalizationService
    {
        private readonly LocalizationConfig config;
        private ISaveService saveService;
        private IEventBus eventBus;

        public LocalizationService(LocalizationConfig config)
        {
            this.config = config;
        }

        public override int Priority => -600;
        public string CurrentLanguage { get; private set; } = "en";

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out saveService);
            registry.TryGet(out eventBus);

            CurrentLanguage = !string.IsNullOrWhiteSpace(saveService?.Data.languageCode)
                ? saveService.Data.languageCode
                : config != null ? config.DefaultLanguage : "en";
        }

        public string Localize(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return string.Empty;
            }

            var entry = config != null ? config.Find(key) : null;
            return entry != null ? entry.GetValue(CurrentLanguage) : $"#{key}";
        }

        public string Format(string key, params object[] args)
        {
            return string.Format(Localize(key), args);
        }

        public void SetLanguage(string languageCode)
        {
            if (string.IsNullOrWhiteSpace(languageCode) || CurrentLanguage == languageCode)
            {
                return;
            }

            CurrentLanguage = languageCode;
            if (saveService != null)
            {
                saveService.Data.languageCode = languageCode;
                saveService.MarkDirty("language");
            }

            eventBus?.Publish(new LanguageChangedSignal(CurrentLanguage));
            Debug.Log($"[Localization] Language changed: {CurrentLanguage}");
        }
    }
}
