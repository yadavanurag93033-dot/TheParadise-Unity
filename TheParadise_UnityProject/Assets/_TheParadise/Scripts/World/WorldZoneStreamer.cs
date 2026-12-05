using System.Collections.Generic;
using UnityEngine;

namespace TheParadise.World
{
    /// <summary>
    /// Lightweight distance-based zone streamer for Android.
    /// Activates detail prop clusters near the player and sleeps distant clusters
    /// to maintain stable 60 FPS and expandable open-world architecture.
    /// </summary>
    public class WorldZoneStreamer : MonoBehaviour
    {
        [SerializeField] private Transform focusTarget;
        [SerializeField] private float activationRadius = 180f;
        [SerializeField] private float checkInterval = 0.5f;
        [SerializeField] private List<GameObject> streamableZones = new List<GameObject>();

        private float _timer;

        public void Configure(Transform target, float radius, List<GameObject> zones)
        {
            focusTarget = target;
            activationRadius = radius;
            streamableZones = zones ?? new List<GameObject>();
        }

        private void Update()
        {
            if (focusTarget == null || streamableZones == null || streamableZones.Count == 0)
                return;

            _timer += Time.deltaTime;
            if (_timer < checkInterval) return;
            _timer = 0f;

            float radiusSq = activationRadius * activationRadius;
            Vector3 refPos = focusTarget.position;

            for (int i = 0; i < streamableZones.Count; i++)
            {
                GameObject zone = streamableZones[i];
                if (zone == null) continue;

                float distSq = (zone.transform.position - refPos).sqrMagnitude;
                bool shouldBeActive = distSq <= radiusSq;
                if (zone.activeSelf != shouldBeActive)
                {
                    zone.SetActive(shouldBeActive);
                }
            }
        }
    }
}
