using System;
using UnityEngine;
using TheParadise.UI;

namespace TheParadise.Gameplay
{
    /// <summary>
    /// 0-to-5 Star Police Wanted & Pursuit System for Aurelia Bay.
    /// Spawns a patrolling Police Cruiser that pursues Anurag while wanted,
    /// and clears stars automatically after evading pursuit.
    /// </summary>
    public class PoliceWantedSystem : MonoBehaviour
    {
        public static PoliceWantedSystem Instance { get; private set; }

        [SerializeField] private Transform playerTransform;
        [SerializeField] private float policeSpeed = 16.5f;
        [SerializeField] private float evadeTimeSeconds = 22f;

        private GameObject _policeCruiser;
        private float _cooldownTimer;

        public int WantedStars { get; private set; }
        public event Action<int> OnWantedChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void SetPlayer(Transform player) => playerTransform = player;

        public void SetWantedLevel(int stars)
        {
            WantedStars = Mathf.Clamp(stars, 0, 5);
            _cooldownTimer = evadeTimeSeconds;
            OnWantedChanged?.Invoke(WantedStars);

            if (WantedStars > 0)
            {
                EnsurePoliceCruiserSpawned();
                if (SubtitleUI.Instance != null)
                {
                    SubtitleUI.Instance.ShowHindiLine("AURELIA POLICE", $"Alert! {WantedStars}-Star Wanted! Anurag ko turant roko!", 3.5f);
                }
            }
            else if (_policeCruiser != null)
            {
                _policeCruiser.SetActive(false);
            }
        }

        public void ClearWantedLevel()
        {
            SetWantedLevel(0);
        }

        private void EnsurePoliceCruiserSpawned()
        {
            if (_policeCruiser == null)
            {
                _policeCruiser = new GameObject("Aurelia_PoliceCruiser");
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                Material bodyMat = new Material(shader) { enableInstancing = true };
                if (bodyMat.HasProperty("_BaseColor")) bodyMat.SetColor("_BaseColor", new Color(0.08f, 0.14f, 0.34f));

                Material sirenMat = new Material(shader) { enableInstancing = true };
                if (sirenMat.HasProperty("_BaseColor")) sirenMat.SetColor("_BaseColor", new Color(1.0f, 0.12f, 0.18f));

                GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
                body.transform.SetParent(_policeCruiser.transform, false);
                body.transform.localPosition = new Vector3(0f, 0.65f, 0f);
                body.transform.localScale = new Vector3(2.0f, 0.95f, 4.4f);
                body.GetComponent<MeshRenderer>().sharedMaterial = bodyMat;

                GameObject siren = GameObject.CreatePrimitive(PrimitiveType.Cube);
                siren.transform.SetParent(_policeCruiser.transform, false);
                siren.transform.localPosition = new Vector3(0f, 1.25f, 0f);
                siren.transform.localScale = new Vector3(1.1f, 0.22f, 0.35f);
                Destroy(siren.GetComponent<Collider>());
                siren.GetComponent<MeshRenderer>().sharedMaterial = sirenMat;
            }

            if (playerTransform != null)
            {
                _policeCruiser.transform.position = playerTransform.position - playerTransform.forward * 28f + Vector3.up * 0.3f;
            }
            _policeCruiser.SetActive(true);
        }

        private void Update()
        {
            if (WantedStars <= 0 || _policeCruiser == null || !_policeCruiser.activeSelf || playerTransform == null)
                return;

            Vector3 toPlayer = playerTransform.position - _policeCruiser.transform.position;
            toPlayer.y = 0f;
            float dist = toPlayer.magnitude;

            if (dist > 6.5f)
            {
                Vector3 dir = toPlayer.normalized;
                _policeCruiser.transform.rotation = Quaternion.Slerp(_policeCruiser.transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 4f);
                _policeCruiser.transform.position += _policeCruiser.transform.forward * ((policeSpeed + WantedStars * 1.5f) * Time.deltaTime);
            }

            // If Anurag gets far away, cool down wanted level
            if (dist > 48f)
            {
                _cooldownTimer -= Time.deltaTime;
                if (_cooldownTimer <= 0f)
                {
                    ClearWantedLevel();
                    if (SubtitleUI.Instance != null)
                    {
                        SubtitleUI.Instance.ShowHindiLine("ANURAG", "Police peeche chhoot gayi! Ab aage badhte hain.", 3.0f);
                    }
                }
            }
            else
            {
                _cooldownTimer = evadeTimeSeconds;
            }
        }
    }
}
