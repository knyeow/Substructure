using Substructure.Core.Config;
using UnityEngine;

namespace Substructure.Core.Save
{
    [CreateAssetMenu(menuName = "Substructure/Save/Save Config", fileName = "SaveConfig")]
    public sealed class SaveConfig : BaseConfigSO
    {
        [SerializeField] private string fileName = "substructure_save.dat";
        [SerializeField] private int currentVersion = 1;
        [SerializeField] private bool useBasicObfuscation = true;
        [SerializeField] private string obfuscationKey = "substructure-core";
        [SerializeField] private float autoSaveIntervalSeconds = 20f;

        public string FileName => string.IsNullOrWhiteSpace(fileName) ? "substructure_save.dat" : fileName;
        public int CurrentVersion => Mathf.Max(1, currentVersion);
        public bool UseBasicObfuscation => useBasicObfuscation;
        public string ObfuscationKey => string.IsNullOrEmpty(obfuscationKey) ? "substructure-core" : obfuscationKey;
        public float AutoSaveIntervalSeconds => Mathf.Max(5f, autoSaveIntervalSeconds);

        public void EnsureDefaults()
        {
            SetIdentity("save-config", 1);
        }
    }
}
