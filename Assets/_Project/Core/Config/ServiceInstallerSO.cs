using Substructure.Core.Services;
using UnityEngine;

namespace Substructure.Core.Config
{
    public abstract class ServiceInstallerSO : ScriptableObject
    {
        public abstract void Install(ServiceRegistry registry, GameInfrastructureConfig config);
    }
}
