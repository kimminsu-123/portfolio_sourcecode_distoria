using System;

namespace ProjectAAA.Utils
{
    public class Singleton<T> : DisposeBase where T : class, new()
    {
        private static T _instance;
        public static T Instance
        {
            get
            {
                if (_instance != null)
                {
                    return _instance;
                }

                _instance = new T();

                return _instance;
            }
        }

        protected override void DisposeNotManagedResources()
        {
            _instance = null;
        }
    }
}