using UnityEngine;

namespace Gameplay.Rendering
{
    /// <summary>
    /// 黑场中允许保留光照的区域。通常挂在带有 Baked Point Light 的对象上。
    /// </summary>
    public class BlackoutLight : MonoBehaviour
    {
        [Tooltip("屏幕空间半径，0~1")]
        [SerializeField, Min(0f)] private float viewportRadius = 0.18f;

        [Tooltip("光晕颜色")]
        [SerializeField] private Color tint = Color.white;

        [Tooltip("亮度倍数")]
        [SerializeField, Min(0f)] private float intensity = 1f;

        [Tooltip("相机超过这个距离后不再显示黑场光晕")]
        [SerializeField, Min(0f)] private float maxViewDistance = 8f;

        public float ViewportRadius => viewportRadius;
        public Color Tint => tint;
        public float Intensity => intensity;
        public float MaxViewDistance => maxViewDistance;
    }
}
