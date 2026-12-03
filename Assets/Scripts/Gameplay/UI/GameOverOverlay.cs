using Framework.Bootstrap;
using Framework.Services.Localization;
using Framework.Services.UI;
using TMPro;
using UnityEngine;

namespace Gameplay.UI
{
    /// <summary>
    /// 结局遮罩：本地化“按任意键退出”，实际退出由 KeyboardEndingTrigger 处理。
    /// </summary>
    public class GameOverOverlay : UIBase
    {
        private const string PressAnyKeyExit = "ui.pressAnyKeyExit";

        [SerializeField] private TMP_Text hint;

        private ILocalizationService _localization;

        protected override void OnCreate()
        {
            base.OnCreate();

            if (hint == null)
                hint = GetComponentInChildren<TMP_Text>(true);
        }

        protected override void OnSetup(object args)
        {
            if (GameRoot.Instance != null)
            {
                _localization = GameRoot.Instance.Services.Get<ILocalizationService>();
                _localization.OnLanguageChanged += RefreshText;
            }

            RefreshText();
        }

        protected override void OnShow()
        {
            RefreshText();
        }

        protected override void OnDestroyed()
        {
            if (_localization != null)
                _localization.OnLanguageChanged -= RefreshText;
        }

        private void RefreshText()
        {
            if (hint == null || _localization == null)
                return;

            hint.text = _localization.GetText(PressAnyKeyExit);
        }
    }
}
