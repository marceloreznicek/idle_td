using System;
using System.Collections.Generic;
using UnityEngine;

namespace IdleTD.Core
{
    /// <summary>
    /// Central service registry for accessing core game systems.
    /// Register services during bootstrap, resolve them anywhere.
    /// All services must implement IService.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, IService> _services = new();

        /// <summary>
        /// Registers a service instance by its interface or concrete type.
        /// Calls Initialize() on the service after registration.
        /// </summary>
        public static void Register<T>(T service) where T : class, IService
        {
            var type = typeof(T);
            if (_services.ContainsKey(type))
            {
                Debug.LogWarning($"[ServiceLocator] Service {type.Name} is already registered. Replacing.");
                _services[type].Shutdown();
            }
            _services[type] = service;
            service.Initialize();
        }

        /// <summary>
        /// Resolves a registered service by type. Throws if not found.
        /// </summary>
        public static T Get<T>() where T : class, IService
        {
            var type = typeof(T);
            if (_services.TryGetValue(type, out var service))
                return (T)service;

            throw new InvalidOperationException(
                $"[ServiceLocator] Service {type.Name} is not registered. " +
                "Ensure it is registered during bootstrap before accessing it.");
        }

        /// <summary>
        /// Tries to resolve a service. Returns true if found, false otherwise.
        /// </summary>
        public static bool TryGet<T>(out T service) where T : class, IService
        {
            var type = typeof(T);
            if (_services.TryGetValue(type, out var raw))
            {
                service = (T)raw;
                return true;
            }
            service = null;
            return false;
        }

        /// <summary>
        /// Returns true if a service of the given type is registered.
        /// </summary>
        public static bool IsRegistered<T>() where T : class, IService
        {
            return _services.ContainsKey(typeof(T));
        }

        /// <summary>
        /// Unregisters a service by type. Calls Shutdown() on it.
        /// </summary>
        public static void Unregister<T>() where T : class, IService
        {
            var type = typeof(T);
            if (_services.TryGetValue(type, out var service))
            {
                service.Shutdown();
                _services.Remove(type);
            }
        }

        /// <summary>
        /// Shuts down and removes all registered services.
        /// Call on application quit or in tests.
        /// </summary>
        public static void Clear()
        {
            foreach (var service in _services.Values)
            {
                service.Shutdown();
            }
            _services.Clear();
        }
    }
}
