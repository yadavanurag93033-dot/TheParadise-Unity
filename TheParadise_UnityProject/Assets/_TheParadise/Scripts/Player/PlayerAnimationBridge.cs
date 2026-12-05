using UnityEngine;

namespace TheParadise.Player
{
    /// <summary>
    /// Drives a standard Humanoid Animator when assigned, and provides crisp
    /// procedural locomotion feedback on the v0.2 prototype rig so Anurag feels
    /// responsive even before custom character animations are imported in v0.7.
    /// </summary>
    public class PlayerAnimationBridge : MonoBehaviour
    {
        [SerializeField] private AnuragController controller;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform visualRoot;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int GroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int JumpHash = Animator.StringToHash("Jump");

        private float _bobTimer;
        private Vector3 _baseVisualLocalPos;

        private void Awake()
        {
            if (controller == null) controller = GetComponent<AnuragController>();
            if (visualRoot != null) _baseVisualLocalPos = visualRoot.localPosition;
        }

        public void SetVisualRoot(Transform root)
        {
            visualRoot = root;
            if (visualRoot != null) _baseVisualLocalPos = visualRoot.localPosition;
        }

        private void Update()
        {
            if (controller == null) return;

            if (animator != null && animator.runtimeAnimatorController != null)
            {
                animator.SetFloat(SpeedHash, controller.NormalizedSpeed, 0.08f, Time.deltaTime);
                animator.SetBool(GroundedHash, controller.IsGrounded);
                if (controller.JustJumped)
                {
                    animator.SetTrigger(JumpHash);
                }
            }

            // Procedural stride bob & forward lean for prototype rig
            if (visualRoot != null)
            {
                float speedNorm = controller.NormalizedSpeed;
                if (controller.IsGrounded && speedNorm > 0.08f)
                {
                    float freq = controller.IsSprinting ? 13f : 8.5f;
                    _bobTimer += Time.deltaTime * freq;
                    float bobY = Mathf.Abs(Mathf.Sin(_bobTimer)) * (controller.IsSprinting ? 0.11f : 0.06f);
                    visualRoot.localPosition = _baseVisualLocalPos + new Vector3(0f, bobY, 0f);
                    float leanAngle = speedNorm * (controller.IsSprinting ? 11f : 5f);
                    visualRoot.localRotation = Quaternion.Lerp(
                        visualRoot.localRotation,
                        Quaternion.Euler(leanAngle, 0f, 0f),
                        Time.deltaTime * 10f
                    );
                }
                else
                {
                    visualRoot.localPosition = Vector3.Lerp(visualRoot.localPosition, _baseVisualLocalPos, Time.deltaTime * 10f);
                    visualRoot.localRotation = Quaternion.Lerp(visualRoot.localRotation, Quaternion.identity, Time.deltaTime * 10f);
                }
            }
        }
    }
}
