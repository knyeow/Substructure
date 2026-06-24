using System;
using System.Collections.Generic;
using Substructure.Core.Config;
using UnityEngine;
using UnityEngine.Audio;

namespace Substructure.Audio
{
    public enum AudioChannel
    {
        Master,
        Music,
        Sfx,
        UI,
        Ambience
    }

    [Serializable]
    public sealed class AudioEventDefinition
    {
        public string eventId;
        public AudioChannel channel = AudioChannel.Sfx;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
        [Range(0.25f, 3f)] public float pitch = 1f;
        public bool loop;
    }

    [CreateAssetMenu(menuName = "Substructure/Audio/Audio Config", fileName = "AudioConfig")]
    public sealed class AudioConfig : BaseConfigSO
    {
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private List<AudioEventDefinition> audioEvents = new List<AudioEventDefinition>();

        public AudioMixer Mixer => mixer;
        public IReadOnlyList<AudioEventDefinition> AudioEvents => audioEvents;

        public void SetMixerIfEmpty(AudioMixer candidate)
        {
            if (mixer == null)
            {
                mixer = candidate;
            }
        }

        public void EnsureDefaults()
        {
            SetIdentity("audio-config", 1);
            Add("ui_click", AudioChannel.UI, null, 0.75f);
            Add("reward_claim", AudioChannel.Sfx, null, 1f);
            Add("purchase_success", AudioChannel.Sfx, null, 1f);
            Add("game_loop_start", AudioChannel.Music, null, 0.5f);
        }

        public AudioEventDefinition FindEvent(string eventId)
        {
            return audioEvents.Find(item => item.eventId == eventId);
        }

        private void Add(string eventId, AudioChannel channel, AudioClip clip, float volume)
        {
            if (audioEvents.Exists(item => item.eventId == eventId))
            {
                return;
            }

            audioEvents.Add(new AudioEventDefinition
            {
                eventId = eventId,
                channel = channel,
                clip = clip,
                volume = volume
            });
        }
    }
}
