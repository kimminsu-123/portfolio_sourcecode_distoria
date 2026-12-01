using System;
using NaughtyAttributes.Test;
using UnityEngine;
using UnityEngine.Events;

namespace ProjectAAA.Interaction
{
    public class TriggerNotifier : MonoBehaviour
    {
        [SerializeField] private UnityEvent<Collider> onTriggerEnterCallback;
        [SerializeField] private UnityEvent<Collider> onTriggerStayCallback;
        [SerializeField] private UnityEvent<Collider> onTriggerExitCallback;

        public Action<Collider> RunTimeOnTriggerEnterCallback { get; set; }
        public Action<Collider> RunTimeOnTriggerStayCallback { get; set; }
        public Action<Collider> RunTimeOnTriggerExitCallback { get; set; }

        public Collider CachedCollider { get; private set; }

        private void Awake()
        {
            CachedCollider = GetComponent<Collider>();
        }

        private void OnTriggerEnter(Collider other)
        {
            onTriggerEnterCallback?.Invoke(other);
            RunTimeOnTriggerEnterCallback?.Invoke(other);
        }

        private void OnTriggerStay(Collider other)
        {
            onTriggerStayCallback?.Invoke(other);
            RunTimeOnTriggerStayCallback?.Invoke(other);
        }

        private void OnTriggerExit(Collider other)
        {
            onTriggerExitCallback?.Invoke(other);
            RunTimeOnTriggerExitCallback?.Invoke(other);
        }
    }
}