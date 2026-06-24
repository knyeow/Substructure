using System.Collections.Generic;
using Substructure.Core.Save;
using Substructure.Core.Services;
using UnityEngine;

namespace Substructure.Audio
{
    public interface IAudioService
    {
        bool Muted { get; }
        float GetVolume(AudioChannel channel);
        void SetVolume(AudioChannel channel, float volume);
        void SetMuted(bool muted);
        void Play(string eventId);
    }

    public sealed class AudioService : GameServiceBase, IAudioService
    {
        private readonly AudioConfig config;
        private readonly Dictionary<AudioChannel, AudioSource> sources = new Dictionary<AudioChannel, AudioSource>();
        private GameObject audioRoot;
        private ISaveService saveService;

        public AudioService(AudioConfig config)
        {
            this.config = config;
        }

        public override int Priority => -450;
        public bool Muted => saveService?.Data.audio.muted ?? false;

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out saveService);
            CreateAudioRoot();
            ApplySavedVolumes();
        }

        protected override void OnShutdown()
        {
            if (audioRoot != null)
            {
                Object.Destroy(audioRoot);
            }
        }

        public float GetVolume(AudioChannel channel)
        {
            var audio = saveService?.Data.audio;
            if (audio == null)
            {
                return 1f;
            }

            switch (channel)
            {
                case AudioChannel.Music:
                    return audio.musicVolume;
                case AudioChannel.Sfx:
                    return audio.sfxVolume;
                case AudioChannel.UI:
                    return audio.uiVolume;
                case AudioChannel.Ambience:
                    return audio.ambienceVolume;
                default:
                    return audio.masterVolume;
            }
        }

        public void SetVolume(AudioChannel channel, float volume)
        {
            if (saveService == null)
            {
                return;
            }

            volume = Mathf.Clamp01(volume);
            switch (channel)
            {
                case AudioChannel.Music:
                    saveService.Data.audio.musicVolume = volume;
                    break;
                case AudioChannel.Sfx:
                    saveService.Data.audio.sfxVolume = volume;
                    break;
                case AudioChannel.UI:
                    saveService.Data.audio.uiVolume = volume;
                    break;
                case AudioChannel.Ambience:
                    saveService.Data.audio.ambienceVolume = volume;
                    break;
                default:
                    saveService.Data.audio.masterVolume = volume;
                    break;
            }

            ApplySavedVolumes();
            saveService.MarkDirty("audio-volume");
        }

        public void SetMuted(bool muted)
        {
            if (saveService == null)
            {
                return;
            }

            saveService.Data.audio.muted = muted;
            ApplySavedVolumes();
            saveService.MarkDirty("audio-muted");
        }

        public void Play(string eventId)
        {
            var definition = config != null ? config.FindEvent(eventId) : null;
            if (definition == null)
            {
                Debug.Log($"[Audio:Mock] Event not configured: {eventId}");
                return;
            }

            if (!sources.TryGetValue(definition.channel, out var source))
            {
                Debug.Log($"[Audio:Mock] Channel missing: {definition.channel}");
                return;
            }

            if (definition.clip == null)
            {
                Debug.Log($"[Audio:Mock] Played event without clip: {eventId}");
                return;
            }

            source.pitch = definition.pitch;
            source.loop = definition.loop;
            source.PlayOneShot(definition.clip, definition.volume);
        }

        private void CreateAudioRoot()
        {
            audioRoot = new GameObject("Core Audio Service");
            Object.DontDestroyOnLoad(audioRoot);

            CreateSource(AudioChannel.Music);
            CreateSource(AudioChannel.Sfx);
            CreateSource(AudioChannel.UI);
            CreateSource(AudioChannel.Ambience);
        }

        private void CreateSource(AudioChannel channel)
        {
            var source = audioRoot.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = channel == AudioChannel.Music || channel == AudioChannel.Ambience;
            sources[channel] = source;
        }

        private void ApplySavedVolumes()
        {
            foreach (var pair in sources)
            {
                pair.Value.mute = Muted;
                pair.Value.volume = GetVolume(pair.Key) * GetVolume(AudioChannel.Master);
            }
        }
    }
}
