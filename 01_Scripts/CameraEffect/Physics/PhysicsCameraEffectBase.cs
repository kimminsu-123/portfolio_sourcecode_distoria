using System;
using KinematicCharacterController;
using ProjectAAA.Core.Managers;
using UnityEngine;

namespace ProjectAAA.CameraEffect
{
    public abstract class PhysicsCameraEffectBase : CameraEffectBase
    {
        [SerializeField] protected Transform pivot;

        protected KinematicCharacterMotor Motor { get; private set; }
        
        public void Execute(KinematicCharacterMotor motor, float deltaTime)
        {
            Motor = motor;
            
            if (CameraEffectFlag.isActive && Motor != null)
            {
                Perform(deltaTime);
            }
        }

        private void LateUpdate()
        {
            if (!CameraEffectManager.Instance.ContainsActionInPhysics(CameraEffectFlag))
            {
                PerformRestore(Time.deltaTime);
            }
        }

        protected abstract void Perform(float deltaTime);
        protected abstract void PerformRestore(float deltaTime);
    }
}