using System;
using System.Collections;
using ProjectAAA.Core.Entity;
using ProjectAAA.Utils;
using UnityEngine;

namespace ProjectAAA.Mob
{
    public class HitVisual : MonoBehaviour
    {
        public float blankTime = 0.1f;
        private LivingEntity _entity;
        private Renderer[] _renderers;
        private Coroutine _updateMatCoroutineInstance;
        private Color[] _orgColors;
        
        private void Awake()
        {
            _entity = GetComponent<LivingEntity>();
            _renderers = GetComponentsInChildren<Renderer>();
            _orgColors = new Color[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
            {
                _orgColors[i] = _renderers[i].material.GetColor("_BaseColor");
            }
        }

        private void Start()
        {
            _entity.onTakeDamage.AddListener(OnTakeDamage);
        }

        private void OnTakeDamage(HitInfo arg0)
        {
            if (_updateMatCoroutineInstance != null)
            {
                StopCoroutine(_updateMatCoroutineInstance);
                _updateMatCoroutineInstance = null;
            }
            
            _updateMatCoroutineInstance = StartCoroutine(UpdateMat());
        }

        private IEnumerator UpdateMat()
        {
            for (var index = 0; index < _renderers.Length; index++)
            {
                var ren = _renderers[index];
                ren.material.SetColor("_BaseColor", Color.red);
            }

            yield return new WaitForSeconds(blankTime);

            for (var index = 0; index < _renderers.Length; index++)
            {
                var ren = _renderers[index];
                ren.material.SetColor("_BaseColor", _orgColors[index]);
            }

            _updateMatCoroutineInstance = null;
        }
    }
}