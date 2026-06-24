using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Substructure.Core.Services
{
    public interface IGameService
    {
        string ServiceName { get; }
        int Priority { get; }
        bool IsInitialized { get; }
        void Initialize(ServiceRegistry registry);
        void Shutdown();
    }

    public abstract class GameServiceBase : IGameService
    {
        public virtual string ServiceName => GetType().Name;
        public virtual int Priority => 0;
        public bool IsInitialized { get; private set; }

        public void Initialize(ServiceRegistry registry)
        {
            if (IsInitialized)
            {
                return;
            }

            OnInitialize(registry);
            IsInitialized = true;
        }

        public void Shutdown()
        {
            if (!IsInitialized)
            {
                return;
            }

            OnShutdown();
            IsInitialized = false;
        }

        protected virtual void OnInitialize(ServiceRegistry registry) { }

        protected virtual void OnShutdown() { }
    }

    public sealed class ServiceRegistry
    {
        private readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

        public event Action<Type, object> ServiceRegistered;

        public void Register<TService>(TService service) where TService : class
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            var type = typeof(TService);
            if (services.TryGetValue(type, out var existing) && ReferenceEquals(existing, service))
            {
                return;
            }

            services[type] = service;
            ServiceRegistered?.Invoke(type, service);
        }

        public bool Contains<TService>() where TService : class
        {
            return services.ContainsKey(typeof(TService));
        }

        public bool TryGet<TService>(out TService service) where TService : class
        {
            if (services.TryGetValue(typeof(TService), out var raw) && raw is TService typed)
            {
                service = typed;
                return true;
            }

            service = null;
            return false;
        }

        public TService Get<TService>() where TService : class
        {
            if (TryGet<TService>(out var service))
            {
                return service;
            }

            throw new InvalidOperationException($"Service is not registered: {typeof(TService).Name}");
        }

        public IReadOnlyList<IGameService> GetGameServices()
        {
            return services.Values
                .OfType<IGameService>()
                .Distinct()
                .OrderBy(service => service.Priority)
                .ThenBy(service => service.ServiceName)
                .ToList();
        }

        public void InitializeAll()
        {
            foreach (var service in GetGameServices())
            {
                try
                {
                    service.Initialize(this);
                    Debug.Log($"[Infrastructure] Initialized service: {service.ServiceName}");
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    throw;
                }
            }
        }

        public void ShutdownAll()
        {
            var servicesToShutdown = GetGameServices().Reverse().ToList();
            foreach (var service in servicesToShutdown)
            {
                try
                {
                    service.Shutdown();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        public void Clear()
        {
            services.Clear();
        }
    }

    public static class ServiceRegistryLocator
    {
        public static ServiceRegistry Current { get; private set; }
        public static bool HasCurrent => Current != null;

        public static void SetCurrent(ServiceRegistry registry)
        {
            Current = registry;
        }

        public static void Clear(ServiceRegistry registry)
        {
            if (ReferenceEquals(Current, registry))
            {
                Current = null;
            }
        }
    }
}
