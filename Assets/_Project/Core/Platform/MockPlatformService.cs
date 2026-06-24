using Substructure.Core.Save;
using Substructure.Core.Services;
using UnityEngine;

namespace Substructure.Core.Platform
{
    public enum RuntimePlatformFamily
    {
        Editor,
        Android,
        IOS,
        WebGL,
        Desktop,
        Unknown
    }

    public interface IPlatformService
    {
        RuntimePlatformFamily PlatformFamily { get; }
        bool IsMobile { get; }
        bool IsWebGL { get; }
        bool PrivacyConsentGranted { get; }
        string StoreName { get; }
        void SetPrivacyConsent(bool granted);
    }

    public sealed class MockPlatformService : GameServiceBase, IPlatformService
    {
        private readonly PlatformConfig config;
        private ISaveService saveService;

        public MockPlatformService(PlatformConfig config)
        {
            this.config = config;
        }

        public override int Priority => -700;
        public RuntimePlatformFamily PlatformFamily { get; private set; }
        public bool IsMobile => PlatformFamily == RuntimePlatformFamily.Android || PlatformFamily == RuntimePlatformFamily.IOS;
        public bool IsWebGL => PlatformFamily == RuntimePlatformFamily.WebGL;
        public bool PrivacyConsentGranted => saveService?.Data.privacyConsentGiven ?? (config != null && config.MockPrivacyConsentGranted);
        public string StoreName => IsWebGL ? "web" : IsMobile ? "mobile-store" : "standalone";

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out saveService);
            PlatformFamily = DetectPlatform();

            if (saveService != null && !saveService.Data.privacyConsentGiven && config != null && config.MockPrivacyConsentGranted)
            {
                SetPrivacyConsent(true);
            }
        }

        public void SetPrivacyConsent(bool granted)
        {
            if (saveService == null)
            {
                return;
            }

            saveService.Data.privacyConsentGiven = granted;
            saveService.MarkDirty("privacy-consent");
        }

        private static RuntimePlatformFamily DetectPlatform()
        {
#if UNITY_EDITOR
            return RuntimePlatformFamily.Editor;
#elif UNITY_ANDROID
            return RuntimePlatformFamily.Android;
#elif UNITY_IOS
            return RuntimePlatformFamily.IOS;
#elif UNITY_WEBGL
            return RuntimePlatformFamily.WebGL;
#elif UNITY_STANDALONE
            return RuntimePlatformFamily.Desktop;
#else
            return RuntimePlatformFamily.Unknown;
#endif
        }
    }
}
