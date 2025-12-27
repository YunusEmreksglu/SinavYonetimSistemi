using System;
using System.Collections.Generic;

namespace SorumlulukSınavı_Deneme2.Core
{
    public static class ServiceContainer
    {
        private static readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();

        public static void Register<T>(T service)
        {
            _services[typeof(T)] = service;
        }

        public static T Resolve<T>()
        {
            if (_services.ContainsKey(typeof(T)))
            {
                return (T)_services[typeof(T)];
            }
            throw new Exception($"Service {typeof(T).Name} not registered.");
        }
    }
}
