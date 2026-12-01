using System;
using System.Collections.Generic;
using System.Linq;
using ProjectAAA.Core.Action;
using ProjectAAA.Core.Managers;
using ProjectAAA.SO;
using ProjectAAA.Utils;
using UnityEngine;
using EventType = ProjectAAA.Core.Managers.EventType;

namespace ProjectAAA.Player.Actions
{
    public class PlayerActionController : MonoBehaviour, IActionable
    {
        public static PlayerInputActions PlayerInput {get; private set;}
        public bool IsAllBlocked => _allActions.Values.All(x => x.BlockCount > 0);
        
        [SerializeField] private List<ActionFlagSO> initialActions;
        
        private readonly Dictionary<ActionFlagSO, ActionBase> _allActions = new();
        private readonly Dictionary<ActionFlagSO, ActionBase> _updateActions = new();
        private readonly Dictionary<ActionFlagSO, ActionBase> _physicsActions = new();

        private void Awake()
        {
            if (PlayerInput == null)
            {
                PlayerInput = new PlayerInputActions();
                PlayerInput.Enable();    
            }
            
            var actions = GetComponentsInChildren<ActionBase>(true);
            foreach (ActionBase action in actions)
            {
                action.Initialize(gameObject);
                _allActions.Add(action.ActionFlag, action);
            }
        }

        private void Start()
        {
            EventManager.Instance.AddListener(EventType.OnHaveFocus, OnHaveFocus);
            EventManager.Instance.AddListener(EventType.OnLostFocus, OnLostFocus);
            
            foreach (ActionBase action in _allActions.Values)
            {
                action.isActive = initialActions.Contains(action.ActionFlag);
            }
        }

        private void OnHaveFocus(Component sender, object[] args)
        {
            PlayerInput.Enable();
        }
        
        private void OnLostFocus(Component sender, object[] args)
        {
            PlayerInput.Disable();
        }

        public void DisableInput()
        {
            PlayerInput.Disable();
        }

        public void EnableInput()
        {
            PlayerInput.Enable();
        }

        private void OnEnable()
        {
            EnableInput();
        }

        private void Update()
        {
            ManageActions(UpdateType.Update);
            KeyValuePair<ActionFlagSO, ActionBase>[] values = _updateActions.ToArray();
            for (int index = values.Length - 1; index >= 0; index--)
            {
                ActionBase action = values[index].Value;
                if (!action.isActive) continue;
                if (action.BlockCount > 0) continue;

                action.Execute();
            }
        }

        private void FixedUpdate()
        {
            ManageActions(UpdateType.FixedUpdate);
            KeyValuePair<ActionFlagSO, ActionBase>[] values = _physicsActions.ToArray();
            for (int index = values.Length - 1; index >= 0; index--)
            {
                ActionBase action = values[index].Value;
                if (!action.isActive) continue;
                if (action.BlockCount > 0) continue;

                action.Execute();
            }
        }
        
        private void ManageActions(UpdateType type)
        {
            foreach (KeyValuePair<ActionFlagSO, ActionBase> kvp in _allActions)
            {
                if (type != kvp.Value.updateType) continue;
                if (kvp.Value.BlockCount <= 0 && kvp.Value.Validate() && kvp.Value.IsPreparedRequireFlags())
                {
                    RegisterAction(kvp.Value.ActionFlag, kvp.Value);
                }
                else
                {
                    UnRegisterAction(kvp.Value.ActionFlag);
                }
            }
        }
        
        public void RegisterAction(ActionFlagSO flag, ActionBase action)
        {
            if (ContainsAction(flag)) return;
            
            switch (action.updateType)
            {
                case UpdateType.Update:
                    _updateActions.Add(action.ActionFlag, action);
                    break;
                case UpdateType.FixedUpdate:
                    _physicsActions.Add(action.ActionFlag, action);
                    break;
            }
            
            action.OnRegister();
        }

        public void UnRegisterAction(ActionFlagSO flag)
        {
            if(!ContainsAction(flag)) return;
            
            if (_updateActions.ContainsKey(flag))
            {
                _updateActions.Remove(flag);
            }
            else if (_physicsActions.ContainsKey(flag))
            {
                _physicsActions.Remove(flag);
            }
            _allActions[flag].OnUnRegister();
        }

        public void BlockAllActions()
        {
            foreach (var kvp in _allActions)
            {
                kvp.Value.BlockCount++;
            }
        }
        
        public void UnBlockAllActions()
        {
            foreach (var kvp in _allActions)
            {
                kvp.Value.BlockCount--;
            }
        }
        
        public void EnableAction(ActionFlagSO flag)
        {
            _allActions[flag].isActive = true;
        }

        public void DisableAction(ActionFlagSO flag)
        {
            _allActions[flag].isActive = false;
        }

        public bool TryGetAction(ActionFlagSO flag, out ActionBase action)
        {
            return _allActions.TryGetValue(flag, out action);
        }

        public bool ContainsAction(ActionFlagSO flag)
        {
            return _updateActions.ContainsKey(flag) || _physicsActions.ContainsKey(flag);
        }
    }
}