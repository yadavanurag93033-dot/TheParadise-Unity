using UnityEngine;
using UnityEngine.UI;

namespace TheParadise.Gameplay
{
    /// <summary>
    /// Top-down orthographic Minimap camera rendering to a lightweight RenderTexture
    /// for Android HUD performance, with one-tap Full Map zoom toggle.
    /// </summary>
    public class MinimapController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Camera minimapCamera;
        [SerializeField] private RawImage minimapImage;
        [SerializeField] private float followHeight = 110f;
        [SerializeField] private float normalOrthoSize = 68f;
        [SerializeField] private float fullMapOrthoSize = 210f;

        private RenderTexture _rt;
        private bool _isFullMap;

        public void Configure(Transform followTarget, Camera mapCam, RawImage uiImage)
        {
            target = followTarget;
            minimapCamera = mapCam;
            minimapImage = uiImage;
        }

        private void Start()
        {
            if (minimapCamera != null && minimapImage != null)
            {
                _rt = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32);
                _rt.name = "AureliaBay_MinimapRT";
                minimapCamera.targetTexture = _rt;
                minimapCamera.orthographic = true;
                minimapCamera.orthographicSize = normalOrthoSize;
                minimapImage.texture = _rt;
            }
        }

        private void OnDestroy()
        {
            if (_rt != null)
            {
                _rt.Release();
                Destroy(_rt);
            }
        }

        public void ToggleMapZoom()
        {
            _isFullMap = !_isFullMap;
            if (minimapCamera != null)
            {
                minimapCamera.orthographicSize = _isFullMap ? fullMapOrthoSize : normalOrthoSize;
            }
        }

        private void LateUpdate()
        {
            if (target == null || minimapCamera == null) return;
            minimapCamera.transform.position = new Vector3(target.position.x, followHeight, target.position.z);
            minimapCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }
    }
}
