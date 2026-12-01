using System;
using System.Collections.Generic;
using DG.Tweening;
using ProjectAAA.Core.Entity;
using ProjectAAA.Mob.Normal;
using ProjectAAA.SO.ShaderEffect;
using ProjectAAA.Utils;
using ProjectAAA.Utils.DataTable;
using UniRx;
using UnityEngine;
using Logger = ProjectAAA.Utils.Logger;
using UnityEngine.Events;

namespace ProjectAAA.Mob
{
    public class MonsterShaderModifier : MonoBehaviour
    {
        [SerializeField] private MonsterShaderModifierDataSO data;

        public UnityEvent onEndDesolveCallback;

        private readonly Dictionary<int, List<Tweener>> _tweeners = new();
        private readonly List<IStatus> _status = new();

        private IStatus CurrentStatus
        {
            get => _currentStatus;
            set
            {
                if (_currentStatus == value)
                {
                    return;
                }
                
                _currentStatus = value;
                _stackSubscription?.Dispose();
                _rendererGroup.SetFloat(MonsterShaderModifierDataSO.DebuffTimePropertyID, 0f);
                if (_currentStatus != null)
                {
                    switch (_currentStatus.StatusType)
                    {
                        case StatusType.Poison:
                            _rendererGroup.SetColor(MonsterShaderModifierDataSO.DebuffColorPropertyID, data.DebuffPoisonColor);
                            break;
                        case StatusType.Burn:
                            _rendererGroup.SetColor(MonsterShaderModifierDataSO.DebuffColorPropertyID, data.DebuffBurnColor);
                            break;
                        case StatusType.Corrosion:
                            _rendererGroup.SetColor(MonsterShaderModifierDataSO.DebuffColorPropertyID, data.DebuffCorrosionColor);
                            break;
                        case StatusType.Wound:
                            _rendererGroup.SetColor(MonsterShaderModifierDataSO.DebuffColorPropertyID, data.DebuffWoundColor);
                            break;
                    }
                    _stackSubscription = _currentStatus.CurrentStack.Subscribe(OnStackedStatus);
                }
            }
        }
        
        private IStatus _currentStatus;
        private IDisposable _stackSubscription;
        
        private RendererGroup _rendererGroup;
        private MonsterBase _monsterBase;

        private void Awake()
        {
            _monsterBase = GetComponent<MonsterBase>();
            _rendererGroup = new RendererGroup(gameObject);
            
            _tweeners.Add(MonsterShaderModifierDataSO.HitTimePropertyID, new List<Tweener>(2));
            _tweeners.Add(MonsterShaderModifierDataSO.DebuffTimePropertyID, new List<Tweener>(2));
            _tweeners.Add(MonsterShaderModifierDataSO.CriticalTimePropertyID, new List<Tweener>(2));
            _tweeners.Add(MonsterShaderModifierDataSO.DesolvePropertyID, new List<Tweener>(2));
        }

        private void Start()
        {
            if (_monsterBase.LivingEntity != null)
            {
                _monsterBase.LivingEntity.onTakeDamage.AddListener(OnTakeDamage);
                _monsterBase.LivingEntity.onDeath.AddListener(OnDeath);   
            }

            if (_monsterBase.StatusMachine != null)
            {
                _monsterBase.StatusMachine.onActiveStatus.AddListener(OnActiveStatus);
                _monsterBase.StatusMachine.onInActiveStatus.AddListener(OnInActiveStatus);
            }
        }

        private void OnEnable()
        {
            _rendererGroup.DOFade(
                MonsterShaderModifierDataSO.DesolvePropertyID, 
                0f,
                1f, 
                data.DeathDesolveFadeTime, 
                data.DeathDesolveFadeCurve, 
                _tweeners[MonsterShaderModifierDataSO.DesolvePropertyID]);
        }

        private void OnDisable()
        {
            Dictionary<int, List<Tweener>>.ValueCollection values = _tweeners.Values;
            foreach (List<Tweener> tweeners in values)
            {
                foreach (Tweener tweener in tweeners)
                {
                    tweener?.Kill();
                }
                tweeners.Clear();
            }
            
            _rendererGroup.SetFloat(MonsterShaderModifierDataSO.HitTimePropertyID, 0f);
            _rendererGroup.SetFloat(MonsterShaderModifierDataSO.DebuffTimePropertyID, 0f);
            _rendererGroup.SetFloat(MonsterShaderModifierDataSO.CriticalTimePropertyID, 1f);
            _rendererGroup.SetFloat(MonsterShaderModifierDataSO.DesolvePropertyID, 0f);
        }

        private void OnTakeDamage(HitInfo hitInfo)
        {
            _rendererGroup.SetColor(MonsterShaderModifierDataSO.HitColorPropertyID,
                !hitInfo.IsCritical ? data.NormalHitColor : data.CriticalHitColor);
            _rendererGroup.DOFade(
                MonsterShaderModifierDataSO.HitTimePropertyID, 
                1f,
                0f, 
                data.HitFadeTime, 
                data.HitFadeCurve, 
                _tweeners[MonsterShaderModifierDataSO.HitTimePropertyID]);
        }

        private void OnDeath()
        {
            _rendererGroup.DOFade(
                MonsterShaderModifierDataSO.DebuffTimePropertyID, 
                _rendererGroup.GetFloat(MonsterShaderModifierDataSO.DebuffTimePropertyID),
                0f, 
                data.DebuffFadeTime, 
                data.DebuffFadeCurve, 
                _tweeners[MonsterShaderModifierDataSO.DebuffTimePropertyID]);
            
            _rendererGroup.DOFade(
                MonsterShaderModifierDataSO.CriticalTimePropertyID, 
                1f,
                0f, 
                data.CriticalFadeTime, 
                data.CriticalFadeCurve, 
                _tweeners[MonsterShaderModifierDataSO.CriticalTimePropertyID]);
            
            _rendererGroup.DOFade(
                MonsterShaderModifierDataSO.DesolvePropertyID, 
                1f,
                0f, 
                data.DeathDesolveFadeTime, 
                data.DeathDesolveFadeCurve, 
                _tweeners[MonsterShaderModifierDataSO.DesolvePropertyID], 
                data.DeathDesolveFadeDealy,
                () => onEndDesolveCallback?.Invoke());
        }
        
        private void OnActiveStatus(IStatus status)
        {
            _status.Add(status);
            
            CurrentStatus = status;
        }

        private void OnInActiveStatus(IStatus status)
        {
            _status.Remove(status);

            CurrentStatus = _status.Count <= 0 ? null : _status[0];
        }

        private void OnStackedStatus(int stack)
        {
            if (CurrentStatus == null)
            {
                return;
            }

            int maxStack = CurrentStatus.StatusType switch
            {
                StatusType.Poison => data.DebuffPoisonMaxStack,
                StatusType.Burn => data.DebuffBurnMaxStack,
                StatusType.Corrosion => data.DebuffCorrosionMaxStack,
                StatusType.Wound => data.DebuffWoundMaxStack,
                _ => 1
            };
            
            float value = Mathf.Clamp01((float)stack / maxStack);
            _rendererGroup.SetFloat(MonsterShaderModifierDataSO.DebuffTimePropertyID, value);
        }
    }
}