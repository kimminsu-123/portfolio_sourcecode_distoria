using ProjectAAA.SO.CameraEffect;
using Logger = ProjectAAA.Utils.Logger;
using UnityEngine;

namespace ProjectAAA.CameraEffect
{
    public class CameraLean : PhysicsCameraEffectBase
    {
        public Transform targetCamera;
        private LeanDataSO _leanData;

        private Vector3 _prevVelocity;
        private Vector3 _dampedAcceleration;
        private Vector3 _dampedAccelerationVel;
        private float _smoothStrength;

        public override void Initialize()
        {
            base.Initialize();
            _smoothStrength = 0f;
            _prevVelocity = Vector3.zero;
        }

        protected override void Setup(EffectDataSO effectData)
        {
            _leanData = effectData as LeanDataSO;
            Logger.Assert(_leanData != null, "Lean", "LeanDataSO is null");
        }

        protected override void Perform(float deltaTime)
        {
            if (_leanData == null) return;

            Vector3 acceleration = Motor.BaseVelocity - _prevVelocity;
            pivot.rotation = RotateLean(deltaTime, acceleration, targetCamera.up);
            _prevVelocity = Motor.BaseVelocity;
        }

        protected override void PerformRestore(float deltaTime)
        {
            Perform(deltaTime);
        }

        private Quaternion RotateLean(float deltaTime, Vector3 acceleration, Vector3 up)
        {
            var planarAcceleration = Vector3.ProjectOnPlane(acceleration, up);
            var damping = planarAcceleration.magnitude > _dampedAcceleration.magnitude
                ? _leanData.AttackDamping
                : _leanData.DecayDamping;

            _dampedAcceleration = Vector3.SmoothDamp
            (
                current: _dampedAcceleration,
                target: planarAcceleration,
                currentVelocity: ref _dampedAccelerationVel,
                smoothTime: damping,
                maxSpeed: float.PositiveInfinity,
                deltaTime: deltaTime
            );

            var leanAxis = Vector3.Cross(_dampedAcceleration.normalized, up).normalized;
            var targetStrength = _leanData.Strength;
            _smoothStrength = Mathf.Lerp(_smoothStrength, targetStrength,
                1f - Mathf.Exp(-_leanData.StrengthResponse * deltaTime));
            return Quaternion.AngleAxis(_dampedAcceleration.magnitude * _smoothStrength, leanAxis) * pivot.rotation;
        }
    }
}