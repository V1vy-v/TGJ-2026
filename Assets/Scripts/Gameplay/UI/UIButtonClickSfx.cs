using System.Collections.Generic;
using Framework.Bootstrap;
using Framework.Services.UI;
using Gameplay.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.UI
{
    /// <summary>
    /// 全局 UI 点击音：扫描 UIRoot 下所有 Button，统一播放 UiClick。
    /// </summary>
    public class UIButtonClickSfx : MonoBehaviour
    {
        private readonly HashSet<Button> _hooked = new();

        private IGameAudio _audio;
        private IUIService _ui;

        private void Start()
        {
            if (GameRoot.Instance == null)
                return;

            GameRoot.Instance.Services.TryGet(out _audio);
            if (GameRoot.Instance.Services.TryGet(out _ui))
                _ui.Opened += OnUIOpened;

            HookAllButtons();
        }

        private void OnDestroy()
        {
            if (_ui != null)
                _ui.Opened -= OnUIOpened;

            foreach (var button in _hooked)
            {
                if (button != null)
                    button.onClick.RemoveListener(PlayClick);
            }

            _hooked.Clear();
        }

        private void OnUIOpened(UIBase ui)
        {
            HookAllButtons();
        }

        private void HookAllButtons()
        {
            foreach (var button in GetComponentsInChildren<Button>(true))
                HookButton(button);
        }

        private void HookButton(Button button)
        {
            if (button == null || !_hooked.Add(button))
                return;

            button.onClick.AddListener(PlayClick);
        }

        private void PlayClick()
        {
            _audio?.PlaySfx(GameSfx.UiClick);
        }
    }
}
