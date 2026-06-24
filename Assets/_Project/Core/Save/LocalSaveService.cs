using System;
using System.IO;
using System.Text;
using Substructure.Core.Events;
using Substructure.Core.Services;
using UnityEngine;

namespace Substructure.Core.Save
{
    public interface ISaveService
    {
        GameSaveData Data { get; }
        string SavePath { get; }
        void Save(string reason = "manual");
        void Load();
        void ResetSave();
        void MarkDirty(string reason = "changed");
    }

    public sealed class LocalSaveService : GameServiceBase, ISaveService
    {
        private readonly SaveConfig config;
        private IEventBus eventBus;
        private bool dirty;
        private float nextAutoSaveTime;

        public LocalSaveService(SaveConfig config)
        {
            this.config = config;
        }

        public override int Priority => -800;
        public GameSaveData Data { get; private set; } = new GameSaveData();

        public string SavePath
        {
            get
            {
                var fileName = config != null ? config.FileName : "substructure_save.dat";
                return Path.Combine(Application.persistentDataPath, fileName);
            }
        }

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out eventBus);
            Load();
        }

        public void Load()
        {
            if (!File.Exists(SavePath))
            {
                Data = CreateDefaultSave();
                Save("first-create");
                return;
            }

            try
            {
                var raw = File.ReadAllText(SavePath);
                var json = Decode(raw);
                Data = JsonUtility.FromJson<GameSaveData>(json) ?? CreateDefaultSave();
                MigrateIfNeeded();
                dirty = false;
                eventBus?.Publish(new SaveChangedSignal("load"));
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Infrastructure] Save load failed. A fresh save will be created. {exception.Message}");
                Data = CreateDefaultSave();
                Save("load-recovery");
            }
        }

        public void Save(string reason = "manual")
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath));
            Data.lastSaveUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            var json = JsonUtility.ToJson(Data, true);
            File.WriteAllText(SavePath, Encode(json));
            dirty = false;
            nextAutoSaveTime = Time.unscaledTime + GetAutoSaveInterval();
            eventBus?.Publish(new SaveChangedSignal(reason));
        }

        public void ResetSave()
        {
            Data = CreateDefaultSave();
            Save("reset");
        }

        public void MarkDirty(string reason = "changed")
        {
            dirty = true;
            eventBus?.Publish(new SaveChangedSignal(reason));

            if (Time.unscaledTime >= nextAutoSaveTime)
            {
                Save("auto");
            }
        }

        protected override void OnShutdown()
        {
            if (dirty)
            {
                Save("shutdown");
            }
        }

        private GameSaveData CreateDefaultSave()
        {
            return new GameSaveData
            {
                version = config != null ? config.CurrentVersion : 1,
                languageCode = Application.systemLanguage == SystemLanguage.Turkish ? "tr" : "en"
            };
        }

        private void MigrateIfNeeded()
        {
            var targetVersion = config != null ? config.CurrentVersion : 1;
            if (Data.version >= targetVersion)
            {
                return;
            }

            // Add explicit version migration steps here as save schema grows.
            Data.version = targetVersion;
            Save("migration");
        }

        private string Encode(string json)
        {
            if (config == null || !config.UseBasicObfuscation)
            {
                return json;
            }

            var bytes = Encoding.UTF8.GetBytes(json);
            var key = Encoding.UTF8.GetBytes(config.ObfuscationKey);
            for (var i = 0; i < bytes.Length; i++)
            {
                bytes[i] = (byte)(bytes[i] ^ key[i % key.Length]);
            }

            return Convert.ToBase64String(bytes);
        }

        private string Decode(string raw)
        {
            if (config == null || !config.UseBasicObfuscation)
            {
                return raw;
            }

            var bytes = Convert.FromBase64String(raw);
            var key = Encoding.UTF8.GetBytes(config.ObfuscationKey);
            for (var i = 0; i < bytes.Length; i++)
            {
                bytes[i] = (byte)(bytes[i] ^ key[i % key.Length]);
            }

            return Encoding.UTF8.GetString(bytes);
        }

        private float GetAutoSaveInterval()
        {
            return config != null ? config.AutoSaveIntervalSeconds : 20f;
        }
    }
}
