using System;
using System.Collections.Generic;
using Substructure.Core.Services;
using UnityEngine;

namespace Substructure.Core.Events
{
    public interface IEventBus
    {
        IDisposable Subscribe<TSignal>(Action<TSignal> handler);
        void Publish<TSignal>(TSignal signal);
    }

    public sealed class EventBus : GameServiceBase, IEventBus
    {
        private readonly Dictionary<Type, List<Delegate>> handlers = new Dictionary<Type, List<Delegate>>();

        public override int Priority => -1000;

        public IDisposable Subscribe<TSignal>(Action<TSignal> handler)
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            var signalType = typeof(TSignal);
            if (!handlers.TryGetValue(signalType, out var signalHandlers))
            {
                signalHandlers = new List<Delegate>();
                handlers[signalType] = signalHandlers;
            }

            signalHandlers.Add(handler);
            return new Subscription(() => signalHandlers.Remove(handler));
        }

        public void Publish<TSignal>(TSignal signal)
        {
            var signalType = typeof(TSignal);
            if (!handlers.TryGetValue(signalType, out var signalHandlers))
            {
                return;
            }

            var snapshot = signalHandlers.ToArray();
            foreach (var handler in snapshot)
            {
                try
                {
                    ((Action<TSignal>)handler).Invoke(signal);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        protected override void OnShutdown()
        {
            handlers.Clear();
        }

        private sealed class Subscription : IDisposable
        {
            private Action dispose;

            public Subscription(Action dispose)
            {
                this.dispose = dispose;
            }

            public void Dispose()
            {
                dispose?.Invoke();
                dispose = null;
            }
        }
    }

    public readonly struct FlowStateChangedSignal
    {
        public FlowStateChangedSignal(string previousState, string nextState)
        {
            PreviousState = previousState;
            NextState = nextState;
        }

        public string PreviousState { get; }
        public string NextState { get; }
    }

    public readonly struct SaveChangedSignal
    {
        public SaveChangedSignal(string reason)
        {
            Reason = reason;
        }

        public string Reason { get; }
    }

    public readonly struct CurrencyChangedSignal
    {
        public CurrencyChangedSignal(string currencyId, int previousAmount, int currentAmount, string reason)
        {
            CurrencyId = currencyId;
            PreviousAmount = previousAmount;
            CurrentAmount = currentAmount;
            Reason = reason;
        }

        public string CurrencyId { get; }
        public int PreviousAmount { get; }
        public int CurrentAmount { get; }
        public string Reason { get; }
    }

    public readonly struct LanguageChangedSignal
    {
        public LanguageChangedSignal(string languageCode)
        {
            LanguageCode = languageCode;
        }

        public string LanguageCode { get; }
    }

    public readonly struct RemoteConfigRefreshedSignal
    {
        public RemoteConfigRefreshedSignal(DateTime refreshedAtUtc)
        {
            RefreshedAtUtc = refreshedAtUtc;
        }

        public DateTime RefreshedAtUtc { get; }
    }

    public readonly struct AnalyticsEventSignal
    {
        public AnalyticsEventSignal(string eventName)
        {
            EventName = eventName;
        }

        public string EventName { get; }
    }

    public readonly struct AdEventSignal
    {
        public AdEventSignal(string placementId, string adType, bool completed)
        {
            PlacementId = placementId;
            AdType = adType;
            Completed = completed;
        }

        public string PlacementId { get; }
        public string AdType { get; }
        public bool Completed { get; }
    }

    public readonly struct ScreenChangedSignal
    {
        public ScreenChangedSignal(string screenId)
        {
            ScreenId = screenId;
        }

        public string ScreenId { get; }
    }
}
