using System;
using System.Collections;
using UnityEngine;

namespace Gameplay.Interaction.Puzzle.SpeakerChain
{
    /// <summary>
    /// 最终接收端：由命中它的喇叭调用 SetHit。
    /// 持续对准达到 successDelay 后判定解谜成功，并点亮子对象里的 Light。
    /// </summary>
    public class SpeakerTarget : MonoBehaviour
    {
        [Header("命中提示")]
        [SerializeField] private Light successLight;

        [Tooltip("持续对准多少秒后点亮提示灯")]
        [SerializeField, Min(0f)] private float successDelay = 3f;

        [Tooltip("失去对准时是否隐藏提示灯")]
        [SerializeField] private bool hideWhenMissed = true;

        private Coroutine _successRoutine;
        private bool _solved;

        public bool IsHit { get; private set; }
        public bool IsSolved => _solved;

        public event Action<bool> HitChanged;
        public event Action Solved;

        private void Awake()
        {
            if (successLight == null)
                successLight = GetComponentInChildren<Light>(true);

            if (successLight != null)
                successLight.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            CancelSuccessRoutine();

            if (successLight != null && !_solved)
                successLight.gameObject.SetActive(false);
        }

        public void SetHit(bool hit)
        {
            if (IsHit == hit)
                return;

            IsHit = hit;

            if (hit)
            {
                if (!_solved)
                    _successRoutine = StartCoroutine(SuccessAfterDelay());
            }
            else
            {
                CancelSuccessRoutine();
                if (!_solved && hideWhenMissed && successLight != null)
                    successLight.gameObject.SetActive(false);
            }

            HitChanged?.Invoke(hit);
        }

        /// <summary>
        /// 由谜题逻辑强制标记成功；重复调用安全。
        /// </summary>
        public void MarkSolved()
        {
            if (_solved)
                return;

            _solved = true;
            CancelSuccessRoutine();

            if (successLight != null)
            {
                successLight.enabled = true;
                successLight.gameObject.SetActive(true);
            }

            Solved?.Invoke();
        }

        private IEnumerator SuccessAfterDelay()
        {
            yield return new WaitForSeconds(successDelay);

            _successRoutine = null;

            if (IsHit)
                MarkSolved();
        }

        private void CancelSuccessRoutine()
        {
            if (_successRoutine == null)
                return;

            StopCoroutine(_successRoutine);
            _successRoutine = null;
        }
    }
}
