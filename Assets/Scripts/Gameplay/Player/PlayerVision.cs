using System;
using Unity.Cinemachine;
using UnityEngine;

namespace Gameplay.Player
{
    [Serializable]
    public struct VisionSettings
    {
        [Tooltip("戴镜时的相机视野角度。")]
        public float normalFov;

        [Tooltip("摘镜时的相机视野角度；通常比戴镜更窄。")]
        public float blindFov;

        [Tooltip("戴镜时第三人称相机与角色的距离。")]
        public float normalRadius;

        [Tooltip("摘镜时第三人称相机与角色的距离；通常更近。")]
        public float blindRadius;

        [Tooltip("戴镜/摘镜过渡的持续时间（秒）。")]
        public float transitionDuration;
    }

    /// <summary>
    /// 只负责眼镜带来的表现变化：相机 FOV 和相机距离。
    /// 环境光、雾、场景灯光交给其它系统。
    /// </summary>
    public sealed class PlayerVision : IDisposable
    {
        private readonly CinemachineCamera _camera;
        private readonly CinemachineOrbitalFollow _orbital;
        private readonly PlayerGlasses _glasses;
        private readonly VisionSettings _settings;

        private float _blend;

        public PlayerVision(CinemachineCamera camera,
            CinemachineOrbitalFollow orbital, PlayerGlasses glasses, VisionSettings settings)
        {
            _camera = camera;
            _orbital = orbital;
            _glasses = glasses;
            _settings = settings;

            Apply(0f);
        }

        public void Tick(float deltaTime)
        {
            float target = _glasses.IsWearing ? 0f : 1f;
            float speed = deltaTime / Mathf.Max(_settings.transitionDuration, 0.01f);

            _blend = Mathf.MoveTowards(_blend, target, speed);
            Apply(_blend);
        }

        public void Dispose()
        {
            // 目前没有事件订阅，预留
        }

        private void Apply(float t)
        {
            if (_camera != null)
            {
                var lens = _camera.Lens;
                lens.FieldOfView = Mathf.Lerp(_settings.normalFov, _settings.blindFov, t);
                _camera.Lens = lens;
            }

            if (_orbital != null)
            {
                _orbital.Radius = Mathf.Lerp(
                    _settings.normalRadius,
                    _settings.blindRadius,
                    t);
            }
        }
    }
}
