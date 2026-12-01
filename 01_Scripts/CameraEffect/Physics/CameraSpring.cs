using ProjectAAA.SO.CameraEffect;
using ProjectAAA.Utils;
using Logger = ProjectAAA.Utils.Logger;
using UnityEngine;

namespace ProjectAAA.CameraEffect
{
    public class CameraSpring : PhysicsCameraEffectBase
    {
        private Vector3 _springPosition;
        private Vector3 _springVelocity;
        
        private SpringDataSO _springData;

        public override void Initialize()
        {
            base.Initialize();
            
            _springPosition = pivot.position;
            _springVelocity = Vector3.zero;
        }

        protected override void Setup(EffectDataSO effectData)
        {
            _springData = effectData as SpringDataSO;
            Logger.Assert(_springData != null, "Spring", "SpringDataSO is null");
            
            _springPosition = pivot.position;
            _springVelocity = Vector3.zero;
        }

        protected override void Perform(float deltaTime)
        {
            if (_springData == null) return;

            pivot.localPosition = Vector3.zero;
            
            Util.SpringDamping(ref _springPosition, ref _springVelocity, pivot.position, _springData.HalfLife,
                _springData.Frequency, deltaTime);

            var relativeSpringPosition = _springPosition - pivot.position;
            var springHeight = Vector3.Dot(relativeSpringPosition, Motor.CharacterUp);

            pivot.localEulerAngles =new Vector3(-springHeight * _springData.AngularDisplacement, 0f, 0f);
            pivot.position += relativeSpringPosition * _springData.LinearDisplacement;
        }

        protected override void PerformRestore(float deltaTime)
        {
            if (_springData == null) return;
            pivot.localPosition = Vector3.Lerp(pivot.localPosition, Vector3.zero, deltaTime);
        }
    }
}