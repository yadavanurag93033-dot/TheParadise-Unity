using System;
using UnityEngine;

namespace TheParadise.Player
{
    /// <summary>
    /// Scans around Anurag for nearby IInteractable targets (vehicles, NPCs, shops, doors)
    /// and notifies the mobile HUD so the Interact button lights up automatically.
    /// </summary>
    public class PlayerInteractionSystem : MonoBehaviour
    {
        [SerializeField] private PlayerInputState inputState;
        [SerializeField] private float interactionRadius = 3.2f;
        [SerializeField] private LayerMask interactableLayers = ~0;

        private readonly Collider[] _overlapBuffer = new Collider[16];
        public IInteractable CurrentTarget { get; private set; }

        public event Action<IInteractable> OnTargetChanged;

        private void Awake()
        {
            if (inputState == null) inputState = GetComponent<PlayerInputState>();
        }

        private void Update()
        {
            ScanForClosestInteractable();

            if (inputState != null && inputState.InteractPressed && CurrentTarget != null)
            {
                if (CurrentTarget.CanInteract(gameObject))
                {
                    CurrentTarget.Interact(gameObject);
                }
            }
        }

        private void ScanForClosestInteractable()
        {
            int count = Physics.OverlapSphereNonAlloc(
                transform.position + Vector3.up,
                interactionRadius,
                _overlapBuffer,
                interactableLayers,
                QueryTriggerInteraction.Collide
            );

            IInteractable best = null;
            float bestDistSq = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                Collider col = _overlapBuffer[i];
                if (col == null) continue;

                IInteractable candidate = col.GetComponentInParent<IInteractable>();
                if (candidate == null || !candidate.CanInteract(gameObject)) continue;

                float distSq = (candidate.InteractionTransform.position - transform.position).sqrMagnitude;
                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    best = candidate;
                }
            }

            if (best != CurrentTarget)
            {
                CurrentTarget = best;
                OnTargetChanged?.Invoke(CurrentTarget);
            }
        }
    }
}
