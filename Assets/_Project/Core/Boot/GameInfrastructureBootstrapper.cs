using System.Collections;
using Substructure.Analytics;
using Substructure.Core.Config;
using Substructure.Core.Services;
using Substructure.Core.State;
using Substructure.UI.Components;
using Substructure.UI.Navigation;
using UnityEngine;

namespace Substructure.Core.Boot
{
    public sealed class GameInfrastructureBootstrapper : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private GameInfrastructureConfig infrastructureConfig;
        [SerializeField] private ServiceInstallerSO serviceInstaller;

        [Header("Scene UI")]
        [SerializeField] private ScreenManager screenManager;
        [SerializeField] private PopupManager popupManager;
        [SerializeField] private ToastView toastView;

        private ServiceRegistry registry;
        private bool initialized;

        public ServiceRegistry Registry => registry;
        public GameInfrastructureConfig Config => infrastructureConfig;

        private void Awake()
        {
            Initialize();
        }

        private IEnumerator Start()
        {
            var flow = registry.Get<IFlowStateService>();
            flow.ChangeState(AppFlowStates.Loading);

            screenManager?.Show("loading");
            yield return new WaitForSecondsRealtime(infrastructureConfig != null ? infrastructureConfig.SimulatedBootDelaySeconds : 0.25f);

            screenManager?.Show("main-menu");
            flow.ChangeState(AppFlowStates.MainMenu);
        }

        private void OnDestroy()
        {
            if (registry != null)
            {
                registry.ShutdownAll();
                ServiceRegistryLocator.Clear(registry);
                registry.Clear();
            }
        }

        public void Initialize()
        {
            if (initialized)
            {
                return;
            }

            if (infrastructureConfig == null)
            {
                Debug.LogError("[Infrastructure] Missing GameInfrastructureConfig on bootstrapper.");
                return;
            }

            if (serviceInstaller == null)
            {
                Debug.LogError("[Infrastructure] Missing ServiceInstaller on bootstrapper.");
                return;
            }

            registry = new ServiceRegistry();
            ServiceRegistryLocator.SetCurrent(registry);
            registry.Register(infrastructureConfig);
            registry.Register(this);

            serviceInstaller.Install(registry, infrastructureConfig);
            registry.InitializeAll();

            if (screenManager != null)
            {
                registry.Register(screenManager);
                screenManager.Initialize(registry);
            }

            if (popupManager != null)
            {
                registry.Register(popupManager);
                popupManager.Initialize();
            }

            if (toastView != null)
            {
                registry.Register(toastView);
            }

            registry.Get<IAnalyticsService>().TrackEvent("bootstrap_complete");
            initialized = true;
        }

        public void SetReferences(GameInfrastructureConfig config, ServiceInstallerSO installer, ScreenManager screens, PopupManager popups, ToastView toast)
        {
            infrastructureConfig = config;
            serviceInstaller = installer;
            screenManager = screens;
            popupManager = popups;
            toastView = toast;
        }
    }
}
