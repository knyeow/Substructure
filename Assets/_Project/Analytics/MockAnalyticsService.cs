using System.Collections.Generic;
using System.Text;
using Substructure.Core.Events;
using Substructure.Core.Services;
using UnityEngine;

namespace Substructure.Analytics
{
    public interface IAnalyticsService
    {
        IReadOnlyList<string> RecentEvents { get; }
        void TrackEvent(string eventName);
        void TrackEvent(string eventName, IReadOnlyDictionary<string, object> parameters);
        void TrackError(string message);
    }

    public sealed class MockAnalyticsService : GameServiceBase, IAnalyticsService
    {
        private readonly AnalyticsConfig config;
        private readonly List<string> recentEvents = new List<string>();
        private IEventBus eventBus;

        public MockAnalyticsService(AnalyticsConfig config)
        {
            this.config = config;
        }

        public override int Priority => -550;
        public IReadOnlyList<string> RecentEvents => recentEvents;

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out eventBus);
            TrackEvent("session_start");
        }

        public void TrackEvent(string eventName)
        {
            TrackEvent(eventName, null);
        }

        public void TrackEvent(string eventName, IReadOnlyDictionary<string, object> parameters)
        {
            if (string.IsNullOrWhiteSpace(eventName))
            {
                return;
            }

            var builder = new StringBuilder(eventName);
            if (parameters != null)
            {
                foreach (var parameter in parameters)
                {
                    builder.Append(' ');
                    builder.Append(parameter.Key);
                    builder.Append('=');
                    builder.Append(parameter.Value);
                }
            }

            var line = builder.ToString();
            recentEvents.Insert(0, line);
            if (recentEvents.Count > 12)
            {
                recentEvents.RemoveAt(recentEvents.Count - 1);
            }

            if (config == null || config.LogToConsole)
            {
                Debug.Log($"[Analytics:Mock] {line}");
            }

            eventBus?.Publish(new AnalyticsEventSignal(eventName));
        }

        public void TrackError(string message)
        {
            TrackEvent("error_logged", new Dictionary<string, object>
            {
                { "message", message }
            });
        }
    }
}
