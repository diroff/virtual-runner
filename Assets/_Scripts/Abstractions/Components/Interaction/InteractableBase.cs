using Abstractions.Components.Zone;
using Abstractions.Interfaces;
using Cysharp.Threading.Tasks;
using Gameplay.Components.Interaction;
using System;
using UnityEngine;

namespace Abstractions.Components.Interaction
{
    public abstract class InteractableBase : MonoBehaviour, IInteractable, IRespawnable
    {
        [Header("Interaction")]
        [SerializeField] private Zone3DBase _interactionZone;

        public event Action<GameObject> OnInteracted;
        public event Action OnHidden;
        public event Action OnRespawned;

        protected virtual void Awake()
        {
            if (_interactionZone == null)
                _interactionZone = GetComponent<Zone3DBase>();
        }

        protected virtual void OnEnable()
        {
            if (_interactionZone != null)
                _interactionZone.OnEnter += HandleEnter;
        }

        protected virtual void OnDisable()
        {
            if (_interactionZone != null)
                _interactionZone.OnEnter -= HandleEnter;
        }

        public virtual bool CanInteract(GameObject interactor)
        {
            return interactor != null;
        }

        public void Interact(GameObject interactor) => Interact(interactor, interactor);

        public void Hide()
        {
            if (!gameObject.activeSelf)
                return;

            OnHidden?.Invoke();
            gameObject.SetActive(false);
        }

        public void Respawn()
        {
            ResetState();
            gameObject.SetActive(true);
            OnRespawned?.Invoke();
        }

        protected abstract void HandleInteraction(GameObject interactor);

        protected virtual void HandleInteraction(GameObject interactor, GameObject origin)
        {
            HandleInteraction(interactor);
        }

        private void Interact(GameObject interactor, GameObject origin)
        {
            if (Time.timeScale <= 0f || !CanInteract(interactor))
                return;

            HandleInteraction(interactor, origin);
            OnInteracted?.Invoke(interactor);
        }

        protected virtual void ResetState()
        {
            if (_interactionZone != null)
                _interactionZone.ResetRuntimeState();
        }

        private void HandleEnter(Collider other)
        {
            var interactor = other.GetComponentInParent<Interactor>();

            if (interactor == null)
                return;

            if (!interactor.IsActive)
                return;

            Interact(interactor.Source, interactor.gameObject);
        }
    }
}
