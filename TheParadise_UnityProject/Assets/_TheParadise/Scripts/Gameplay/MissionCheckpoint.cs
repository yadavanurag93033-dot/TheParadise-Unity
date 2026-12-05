using System;
using UnityEngine;
using TheParadise.Vehicles;

namespace TheParadise.Gameplay
{
    /// <summary>
    /// Glowing 3D mission checkpoint beacon that detects Anurag both on-foot and while driving.
    /// </summary>
    public class MissionCheckpoint : MonoBehaviour
    {
        public event Action OnCheckpointReached;
        private bool _armed;

        public void ActivateAt(Vector3 position)
        {
            transform.position = position;
            gameObject.SetActive(true);
            _armed = true;
        }

        public void Deactivate()
        {
            _armed = false;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (_armed)
            {
                transform.Rotate(Vector3.up, 75f * Time.deltaTime, Space.World);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_armed || other == null) return;

            bool isPlayer = other.CompareTag("Player");
            if (!isPlayer)
            {
                VehicleController vc = other.GetComponentInParent<VehicleController>();
                if (vc != null && vc.IsDriven) isPlayer = true;
            }

            if (isPlayer)
            {
                _armed = false;
                OnCheckpointReached?.Invoke();
            }
        }
    }
}
