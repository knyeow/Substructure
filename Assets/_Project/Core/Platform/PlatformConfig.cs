using Substructure.Core.Config;
using UnityEngine;

namespace Substructure.Core.Platform
{
    [CreateAssetMenu(menuName = "Substructure/Platform/Platform Config", fileName = "PlatformConfig")]
    public sealed class PlatformConfig : BaseConfigSO
    {
        [SerializeField] private bool mockPrivacyConsentGranted = true;
        [SerializeField] private bool enableMobileAdapters = true;
        [SerializeField] private bool enableWebGLAdapters = true;

        public bool MockPrivacyConsentGranted => mockPrivacyConsentGranted;
        public bool EnableMobileAdapters => enableMobileAdapters;
        public bool EnableWebGLAdapters => enableWebGLAdapters;

        public void EnsureDefaults()
        {
            SetIdentity("platform-config", 1);
        }
    }
}
