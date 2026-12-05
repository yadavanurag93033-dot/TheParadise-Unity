using UnityEngine;
using TheParadise.Player;
using TheParadise.UI;

namespace TheParadise.AI
{
    public enum NpcRoutineState
    {
        Walking,
        RoutinePause,
        TalkingToPlayer
    }

    /// <summary>
    /// Mobile-optimized Aurelia Bay pedestrian with sidewalk pathing, daily routine pauses,
    /// and interactive Hindi street dialogue (+ AudioSource hook for Hindi voiceover clips).
    /// </summary>
    public class PedestrianAgent : MonoBehaviour, IInteractable
    {
        private static readonly string[] HindiCitizenLines =
        {
            "Arey Anurag bhai! Aurelia Bay mein aaj mausam zabardast hai.",
            "Suna hai Syndicate ke log Harbor Docks par phir active ho gaye hain... sambhal ke rehna!",
            "Bhai teri entry aur style ekdum solid hai! Poora shehar jaanta hai tujhe.",
            "Neon Beachfront par raat ko bheed bahut badh jaati hai, gaadi dhyan se chalana.",
            "Agar nayi ride chahiye toh Aurelia Garage mein sab set mil jayega!",
            "Police aajkal Downtown mein kaafi patrolling kar rahi hai, alert rehna bhai."
        };

        [SerializeField] private string npcName = "Aurelia Citizen";
        [SerializeField] private float walkSpeed = 2.1f;
        [SerializeField] private AudioSource voiceAudioSource;
        [SerializeField] private AudioClip hindiVoiceClip;

        private Vector3[] _waypoints;
        private int _currentWaypoint;
        private NpcRoutineState _state = NpcRoutineState.Walking;
        private float _stateTimer;
        private Transform _talkTarget;

        public string InteractionPrompt => $"BAAT KARO ({npcName.ToUpper()})";
        public Transform InteractionTransform => transform;

        public void Initialize(string citizenName, Vector3[] route, int startIndex, float speed)
        {
            npcName = citizenName;
            _waypoints = route;
            _currentWaypoint = Mathf.Clamp(startIndex, 0, route.Length - 1);
            walkSpeed = speed;
            transform.position = route[_currentWaypoint];
            voiceAudioSource = GetComponent<AudioSource>();
        }

        public bool CanInteract(GameObject interactor)
        {
            return interactor != null;
        }

        public void Interact(GameObject interactor)
        {
            _state = NpcRoutineState.TalkingToPlayer;
            _stateTimer = 4.2f;
            _talkTarget = interactor.transform;

            string line = HindiCitizenLines[Random.Range(0, HindiCitizenLines.Length)];
            if (SubtitleUI.Instance != null)
            {
                SubtitleUI.Instance.ShowHindiLine(npcName, line, 4.2f);
            }

            if (voiceAudioSource != null && hindiVoiceClip != null)
            {
                voiceAudioSource.PlayOneShot(hindiVoiceClip);
            }

            Debug.Log($"[THE PARADISE - HINDI DIALOGUE] {npcName}: "{line}"");
        }

        public void TickAgent(float dt)
        {
            if (_waypoints == null || _waypoints.Length == 0) return;

            if (_state == NpcRoutineState.TalkingToPlayer)
            {
                if (_talkTarget != null)
                {
                    Vector3 lookDir = _talkTarget.position - transform.position;
                    lookDir.y = 0f;
                    if (lookDir.sqrMagnitude > 0.01f)
                    {
                        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), dt * 6f);
                    }
                }

                _stateTimer -= dt;
                if (_stateTimer <= 0f) _state = NpcRoutineState.Walking;
                return;
            }

            if (_state == NpcRoutineState.RoutinePause)
            {
                _stateTimer -= dt;
                if (_stateTimer <= 0f) _state = NpcRoutineState.Walking;
                return;
            }

            Vector3 target = _waypoints[_currentWaypoint];
            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude < 1.0f)
            {
                _currentWaypoint = (_currentWaypoint + 1) % _waypoints.Length;
                // 25% chance to take a brief daily routine pause at the corner
                if (Random.value < 0.25f)
                {
                    _state = NpcRoutineState.RoutinePause;
                    _stateTimer = Random.Range(2.0f, 5.0f);
                }
                return;
            }

            Vector3 dir = toTarget.normalized;
            transform.position += dir * (walkSpeed * dt);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), dt * 6f);
        }
    }
}
