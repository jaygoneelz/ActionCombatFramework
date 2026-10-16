using UnityEngine;

namespace ActionCombat.Combat.Effects
{
    /// <summary>
    /// Additional camera effects for combat feel:
    /// - Zoom punch: brief FOV change on heavy hits
    /// - Chromatic aberration pulse (via post-processing if available)
    /// 
    /// Works with any Camera. Place on the Main Camera GameObject.
    /// </summary>
    public class CameraEffects : MonoBehaviour
    {
        [Header("Zoom Punch")]
        [SerializeField] private float zoomAmount = 3f;
        [SerializeField] private float zoomSpeed = 15f;

        private Camera cam;
        private float baseFOV;
        private float targetFOV;
        private bool isZooming;

        private static CameraEffects instance;

        private void Awake()
        {
            instance = this;
            cam = GetComponent<Camera>();
            if (cam == null) cam = Camera.main;
            if (cam != null) baseFOV = cam.fieldOfView;
        }

        private void Update()
        {
            if (cam == null || !isZooming) return;

            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, zoomSpeed * Time.unscaledDeltaTime);

            if (Mathf.Abs(cam.fieldOfView - targetFOV) < 0.1f)
            {
                // Snap back to base
                if (Mathf.Abs(targetFOV - baseFOV) < 0.5f)
                {
                    cam.fieldOfView = baseFOV;
                    isZooming = false;
                }
                else
                {
                    targetFOV = baseFOV;
                }
            }
        }

        /// <summary>
        /// Briefly zoom the camera in. Creates an impact punch feeling.
        /// </summary>
        public static void ZoomPunch(float intensity = 1f)
        {
            if (instance == null || instance.cam == null) return;

            instance.targetFOV = instance.baseFOV - (instance.zoomAmount * intensity);
            instance.isZooming = true;
        }
    }
}
