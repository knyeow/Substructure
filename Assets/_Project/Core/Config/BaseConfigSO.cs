using UnityEngine;

namespace Substructure.Core.Config
{
    public abstract class BaseConfigSO : ScriptableObject
    {
        [SerializeField] private string configId;
        [SerializeField] private int schemaVersion = 1;

        public string ConfigId => string.IsNullOrWhiteSpace(configId) ? name : configId;
        public int SchemaVersion => schemaVersion;

        public void SetIdentity(string id, int version)
        {
            if (string.IsNullOrWhiteSpace(configId))
            {
                configId = id;
            }

            if (schemaVersion <= 0)
            {
                schemaVersion = version;
            }
        }
    }
}
