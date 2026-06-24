using Substructure.Analytics;
using Substructure.Audio;
using Substructure.Core.Services;
using Substructure.Core.State;
using Substructure.UI.Navigation;
using UnityEngine;
using UnityEngine.UI;

namespace Substructure.Game.Sample
{
    public sealed class SampleMainMenuController : MonoBehaviour
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingsButton;

        private ScreenManager screenManager;
        private PopupManager popupManager;
        private IFlowStateService flowState;
        private IAnalyticsService analytics;
        private IAudioService audioService;

        private void Start()
        {
            if (!ServiceRegistryLocator.HasCurrent)
            {
                return;
            }

            var registry = ServiceRegistryLocator.Current;
            registry.TryGet(out screenManager);
            registry.TryGet(out popupManager);
            registry.TryGet(out flowState);
            registry.TryGet(out analytics);
            registry.TryGet(out audioService);

            startButton?.onClick.AddListener(StartSample);
            settingsButton?.onClick.AddListener(OpenSettings);
        }

        private void OnDestroy()
        {
            startButton?.onClick.RemoveListener(StartSample);
            settingsButton?.onClick.RemoveListener(OpenSettings);
        }

        private void StartSample()
        {
            audioService?.Play("ui_click");
            audioService?.Play("game_loop_start");
            analytics?.TrackEvent("game_loop_start");
            flowState?.ChangeState(AppFlowStates.Gameplay);
            screenManager?.Show("gameplay");
        }

        private void OpenSettings()
        {
            audioService?.Play("ui_click");
            popupManager?.Show("settings");
        }

        public void SetReferences(Button start, Button settings)
        {
            startButton = start;
            settingsButton = settings;
        }
    }
}
