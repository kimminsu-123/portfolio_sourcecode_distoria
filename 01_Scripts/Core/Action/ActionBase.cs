using System.Collections.Generic;
using ProjectAAA.SO;
using ProjectAAA.Utils;
using UnityEngine;
using Logger = ProjectAAA.Utils.Logger;

namespace ProjectAAA.Core.Action
{   
    public abstract class ActionBase : MonoBehaviour
    {
        public enum Status
        {
            UnRegistered,
            Registered,
        }
        
        public bool isActive = true;
        public UpdateType updateType = UpdateType.Update;

        public int BlockCount
        {
            get => _blockCount;
            set
            {
                _blockCount = Mathf.Max(0, value);
                OnBlockChanged();
            }
        }
        public Status CurrentStatus { get; private set; } = Status.UnRegistered;

        public ActionFlagSO ActionFlag => actionFlag;
        
        [SerializeField] private ActionFlagSO actionFlag;
        [SerializeField] private List<ActionFlagSO> requiredActionFlags;
        [SerializeField] private List<ActionFlagSO> blockingActionFlags;
        
        private IActionable _actionable;
        private int _blockCount;

        public bool IsPreparedRequireFlags()
        {
            bool ret = true;
            foreach (ActionFlagSO flag in requiredActionFlags)
            {
                ret &= _actionable.ContainsAction(flag) 
                       && _actionable.TryGetAction(flag, out ActionBase action) 
                       && action.isActive;
            }
            return ret;
        }
        
        public virtual void Initialize(GameObject target)
        {
            _actionable = target.GetComponent<IActionable>();
            
            Logger.Assert(_actionable != null, "ActionBase Initialize", $"Actionable is null {_actionable}");
            
            CurrentStatus = Status.UnRegistered;
        }

        public virtual void OnRegister()
        {
            if (CurrentStatus == Status.UnRegistered)
            {
                foreach (ActionFlagSO flag in blockingActionFlags)
                {
                    if (_actionable.TryGetAction(flag, out ActionBase action))
                    {
                        action.BlockCount++;
                    }
                }   
            }
            CurrentStatus = Status.Registered;
        }
        
        public virtual void OnUnRegister() 
        {
            if (CurrentStatus == Status.Registered)
            {
                foreach (ActionFlagSO flag in blockingActionFlags)
                {
                    if (_actionable.TryGetAction(flag, out ActionBase action))
                    {
                        action.BlockCount--;
                    }
                }
            }
            
            CurrentStatus = Status.UnRegistered;
        }

        protected virtual void OnBlockChanged() { }

        protected void ForceUnRegister()
        {
            _actionable.UnRegisterAction(actionFlag);
        }
        
        public abstract void Execute();
        public abstract bool Validate();
    }
}