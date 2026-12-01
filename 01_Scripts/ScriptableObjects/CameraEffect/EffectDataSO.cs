using ProjectAAA.SO;
using UnityEngine;

namespace ProjectAAA.SO.CameraEffect
{
    public abstract class EffectDataSO : BaseSO
    {
        [SerializeField] private CameraEffectFlagSO cameraEffectFlagSo;
        public CameraEffectFlagSO CameraEffectFlagSo => cameraEffectFlagSo;
    }
}