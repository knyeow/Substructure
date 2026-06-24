using Substructure.Audio;
using Substructure.Core.Services;
using Substructure.Localization;
using Substructure.UI.Navigation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Substructure.Game.Sample
{
    public sealed class SampleSettingsPopupController : MonoBehaviour
    {
        [SerializeField] private Button closeButton;
        [SerializeField] private Toggle muteToggle;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private Button englishButton;
        [SerializeField] private Button turkishButton;
        [SerializeField] private TMP_Text languageValueLabel;

        private PopupManager popupManager;
        private IAudioService audioService;
        private ILocalizationService localization;
        private bool refreshing;

        private void Start()
        {
            if (!ServiceRegistryLocator.HasCurrent)
            {
                return;
            }

            var registry = ServiceRegistryLocator.Current;
            registry.TryGet(out popupManager);
            registry.TryGet(out audioService);
            registry.TryGet(out localization);

            closeButton?.onClick.AddListener(Close);
            muteToggle?.onValueChanged.AddListener(SetMuted);
            musicSlider?.onValueChanged.AddListener(SetMusicVolume);
            sfxSlider?.onValueChanged.AddListener(SetSfxVolume);
            englishButton?.onClick.AddListener(SetEnglish);
            turkishButton?.onClick.AddListener(SetTurkish);
            RefreshControls();
        }

        private void OnDestroy()
        {
            closeButton?.onClick.RemoveListener(Close);
            muteToggle?.onValueChanged.RemoveListener(SetMuted);
            musicSlider?.onValueChanged.RemoveListener(SetMusicVolume);
            sfxSlider?.onValueChanged.RemoveListener(SetSfxVolume);
            englishButton?.onClick.RemoveListener(SetEnglish);
            turkishButton?.onClick.RemoveListener(SetTurkish);
        }

        private void RefreshControls()
        {
            refreshing = true;
            muteToggle?.SetIsOnWithoutNotify(audioService != null && audioService.Muted);
            musicSlider?.SetValueWithoutNotify(audioService != null ? audioService.GetVolume(AudioChannel.Music) : 1f);
            sfxSlider?.SetValueWithoutNotify(audioService != null ? audioService.GetVolume(AudioChannel.Sfx) : 1f);

            if (languageValueLabel != null)
            {
                languageValueLabel.text = localization != null && localization.CurrentLanguage == "tr" ? "Turkce" : "English";
            }

            refreshing = false;
        }

        private void Close()
        {
            audioService?.Play("ui_click");
            popupManager?.Hide("settings");
        }

        private void SetMuted(bool muted)
        {
            if (refreshing)
            {
                return;
            }

            audioService?.SetMuted(muted);
        }

        private void SetMusicVolume(float value)
        {
            if (!refreshing)
            {
                audioService?.SetVolume(AudioChannel.Music, value);
            }
        }

        private void SetSfxVolume(float value)
        {
            if (!refreshing)
            {
                audioService?.SetVolume(AudioChannel.Sfx, value);
            }
        }

        private void SetEnglish()
        {
            if (refreshing)
            {
                return;
            }

            localization?.SetLanguage("en");
            RefreshControls();
        }

        private void SetTurkish()
        {
            if (refreshing)
            {
                return;
            }

            localization?.SetLanguage("tr");
            RefreshControls();
        }

        public void SetReferences(Button close, Toggle mute, Slider music, Slider sfx, Button english, Button turkish, TMP_Text languageValue)
        {
            closeButton = close;
            muteToggle = mute;
            musicSlider = music;
            sfxSlider = sfx;
            englishButton = english;
            turkishButton = turkish;
            languageValueLabel = languageValue;
        }
    }
}
