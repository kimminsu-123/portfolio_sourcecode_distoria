using KinematicCharacterController;
using ProjectAAA.Core.Action;
using ProjectAAA.Core.Managers;
using ProjectAAA.SO;
using ProjectAAA.SO.CameraEffect;
using Unity.Collections;
using UnityEngine;
using Logger = ProjectAAA.Utils.Logger;

namespace ProjectAAA.Player.Actions
{
    public abstract class PlayerActionBase : ActionBase
    {
        [SerializeField] protected PlayerStatSO stat;
        [SerializeField] protected EffectDataSO[] effectData;

        protected PlayerCamera PlayerCamera { get; private set; }
        protected KinematicCharacterMotor Motor {get; private set;}
        protected PlayerController PlayerController {get; private set;}
        protected Camera Camera {get; private set;}
    
        public override void Initialize(GameObject target)
        {
            base.Initialize(target);
            PlayerCamera ??= target.GetComponentInChildren<PlayerCamera>();
            Motor ??= target.GetComponent<KinematicCharacterMotor>();
            PlayerController ??= target.GetComponent<PlayerController>();
            Camera = Camera.main;
        }

        public override void OnRegister()
        {
            base.OnRegister();
            CameraEffectManager.Instance.Register(effectData);
        }

        public override void OnUnRegister()
        {
            base.OnUnRegister();
            CameraEffectManager.Instance.UnRegister(effectData);
        }

        protected override void OnBlockChanged()
        {
            if (BlockCount > 0)
            {
                CameraEffectManager.Instance.UnRegister(effectData);
            }
            else
            {
                if (CurrentStatus == Status.Registered)
                {
                    CameraEffectManager.Instance.Register(effectData);
                }
            }
        }

        public override void Execute()
        {
            
        }
    }
}