using UnityEngine;

namespace ProjectAAA.SO.CameraEffect.Visual
{
    [CreateAssetMenu(fileName = "ChromaticEffectDataSO", menuName = "Scriptable Objects/EffectDataSO/ChromaticEffectDataSO")]
    public class ChromaticEffectDataSO : EffectDataSO
    {
        [SerializeField] private AnimationCurve animationCurve;
        
        public AnimationCurve AnimationCurve => animationCurve;
    }
}