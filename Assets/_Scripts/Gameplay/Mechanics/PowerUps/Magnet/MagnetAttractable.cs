using Abstractions.Components.Interaction;
using Abstractions.Interfaces;
using UnityEngine;

namespace Gameplay.Mechanics.PowerUps.Magnet
{
    public sealed class MagnetAttractable : MonoBehaviour, IRespawnable
    {
        [SerializeField] private InteractableBase _interactable;

        private Vector3 _initialLocalPosition;

        public GameObject LastAttractor { get; private set; }
        public InteractableBase Interactable => _interactable;

        private void Awake()
        {
            _initialLocalPosition = transform.localPosition;
            if (_interactable == null)
                _interactable = GetComponent<InteractableBase>();
        }

        public void Respawn()
        {
            LastAttractor = null;
            transform.localPosition = _initialLocalPosition;
        }

        public bool AttractTo(Vector3 target, float speed, float collectRadius, GameObject interactor, float deltaTime)
        {
            if (!gameObject.activeInHierarchy || _interactable == null || interactor == null)
                return false;

            var previousPosition = transform.position;
            var nextPosition = Vector3.MoveTowards(previousPosition, target, speed * deltaTime);
            if ((nextPosition - previousPosition).sqrMagnitude > 0f)
                LastAttractor = interactor;

            transform.position = nextPosition;

            if ((transform.position - target).sqrMagnitude <= collectRadius * collectRadius && _interactable.CanInteract(interactor))
            {
                _interactable.Interact(interactor);
                return false;
            }

            return gameObject.activeInHierarchy;
        }
    }
}
