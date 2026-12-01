using System;
using ProjectAAA.Core.Managers;
using UnityEngine;
using Logger = ProjectAAA.Utils.Logger;

namespace ProjectAAA.UI
{
    public abstract class UiBase : MonoBehaviour,IUIClick, IUIShow
    {
        protected abstract Type RegisterType { get; }

        private void Awake()
        {
            UiManager.Instance.Register(RegisterType, this);
            OnAwake();
        }
        
        private void OnDestroy()
        {
            UiManager.Instance.UnRegister(RegisterType);
            OnRelease();
        }
        
        protected virtual void OnAwake() {}
        protected virtual void OnRelease() {}
        public virtual void Click() {}
        public virtual void Show() {}
        public virtual void Hide() {}
    }
}