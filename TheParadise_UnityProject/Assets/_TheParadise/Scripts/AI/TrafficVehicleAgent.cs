using UnityEngine;

namespace TheParadise.AI
{
    /// <summary>
    /// Lightweight mobile-friendly Traffic AI vehicle that cruises along Aurelia Bay lanes
    /// and brakes smoothly when detecting Anurag, pedestrians, or other cars ahead.
    /// </summary>
    public class TrafficVehicleAgent : MonoBehaviour
    {
        [SerializeField] private float cruiseSpeed = 12.5f;
        [SerializeField] private float detectionDistance = 9.5f;
        [SerializeField] private LayerMask obstacleMask = ~0;

        private Vector3[] _laneWaypoints;
        private int _currentIndex;
        private float _currentSpeed;

        public void Initialize(Vector3[] lane, int startIndex, float speed)
        {
            _laneWaypoints = lane;
            _currentIndex = Mathf.Clamp(startIndex, 0, lane.Length - 1);
            cruiseSpeed = speed;
            transform.position = lane[_currentIndex];
            _currentSpeed = speed * 0.5f;
        }

        public void TickTraffic(float dt)
        {
            if (_laneWaypoints == null || _laneWaypoints.Length == 0) return;

            // Check forward clearance to avoid ramming Anurag or other traffic
            bool blocked = Physics.Raycast(
                transform.position + Vector3.up * 0.8f,
                transform.forward,
                out RaycastHit hit,
                detectionDistance,
                obstacleMask,
                QueryTriggerInteraction.Ignore
            ) && !hit.transform.IsChildOf(transform);

            float targetSpeed = blocked ? 0f : cruiseSpeed;
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, targetSpeed, (blocked ? 22f : 8f) * dt);

            Vector3 target = _laneWaypoints[_currentIndex];
            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude < 4.5f)
            {
                _currentIndex = (_currentIndex + 1) % _laneWaypoints.Length;
                return;
            }

            if (_currentSpeed > 0.05f)
            {
                Vector3 dir = toTarget.normalized;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), dt * 4.5f);
                transform.position += transform.forward * (_currentSpeed * dt);
            }
        }
    }
}
