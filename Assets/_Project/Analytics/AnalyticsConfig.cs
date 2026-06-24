using System;
using System.Collections.Generic;
using Substructure.Core.Config;
using UnityEngine;

namespace Substructure.Analytics
{
    [Serializable]
    public sealed class AnalyticsEventDefinition
    {
        public string eventName;
        public string description;
    }

    [CreateAssetMenu(menuName = "Substructure/Analytics/Analytics Config", fileName = "AnalyticsConfig")]
    public sealed class AnalyticsConfig : BaseConfigSO
    {
        [SerializeField] private bool logToConsole = true;
        [SerializeField] private List<AnalyticsEventDefinition> defaultEvents = new List<AnalyticsEventDefinition>();

        public bool LogToConsole => logToConsole;
        public IReadOnlyList<AnalyticsEventDefinition> DefaultEvents => defaultEvents;

        public void EnsureDefaults()
        {
            SetIdentity("analytics-config", 1);
            Add("session_start", "App session started.");
            Add("game_loop_start", "Sample game loop started.");
            Add("game_loop_end", "Sample game loop ended.");
            Add("economy_transaction", "Currency or item transaction.");
            Add("ad_rewarded_completed", "Rewarded ad mock completed.");
            Add("ad_interstitial_shown", "Interstitial ad mock shown.");
            Add("remote_config_refresh", "Remote config mock refreshed.");
            Add("error_logged", "Diagnostic error logged.");
        }

        private void Add(string eventName, string description)
        {
            if (defaultEvents.Exists(item => item.eventName == eventName))
            {
                return;
            }

            defaultEvents.Add(new AnalyticsEventDefinition
            {
                eventName = eventName,
                description = description
            });
        }
    }
}
