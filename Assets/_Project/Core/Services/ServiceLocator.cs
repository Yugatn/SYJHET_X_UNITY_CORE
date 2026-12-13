using System;
using System.Collections.Generic;

namespace AmbivalentSolipsism.Core.Services
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new Dictionary<Type, object>();

        public static void Register<T>(T service) where T : class
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            Services[typeof(T)] = service;
        }

        public static T Get<T>() where T : class
        {
            if (Services.TryGetValue(typeof(T), out object service)) return (T)service;
            throw new InvalidOperationException("Сервис не зарегистрирован: " + typeof(T).FullName);
        }

        public static bool TryGet<T>(out T service) where T : class
        {
            if (Services.TryGetValue(typeof(T), out object raw)) { service = (T)raw; return true; }
            service = null;
            return false;
        }

        public static bool IsRegistered<T>() where T : class { return Services.ContainsKey(typeof(T)); }
        public static void Unregister<T>() where T : class { Services.Remove(typeof(T)); }
        public static void Clear() { Services.Clear(); }
    }
}
