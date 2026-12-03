using Framework.Bootstrap;
using Framework.Services.Localization;
using Framework.Services.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Gameplay.UI
{
    public class AboutOverlay : UIBase
    {
        [SerializeField] private TMP_Text part1;
        [SerializeField] private TMP_Text part2;
        [SerializeField] private TMP_Text part3;
        [SerializeField] private Button backButton;

        private ILocalizationService _localization;
        private IUIService _ui;

        protected override void OnCreate()
        {
            base.OnCreate();

            if (GameRoot.Instance != null)
            {
                _ui = GameRoot.Instance.Services.Get<IUIService>();
                _localization = GameRoot.Instance.Services.Get<ILocalizationService>();
            }

            if (part1 == null) part1 = FindText("1");
            if (part2 == null) part2 = FindText("2");
            if (part3 == null) part3 = FindText("3");
            if (backButton == null) backButton = FindButton("Back");

            if (backButton != null)
                backButton.onClick.AddListener(CloseAbout);

            if (_localization != null)
                _localization.OnLanguageChanged += RefreshText;
        }

        protected override void OnShow()
        {
            RefreshText();
        }

        protected override void OnDestroyed()
        {
            if (backButton != null)
                backButton.onClick.RemoveListener(CloseAbout);

            if (_localization != null)
                _localization.OnLanguageChanged -= RefreshText;
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseAbout();
        }

        private void CloseAbout()
        {
            _ui?.Close<AboutOverlay>();
        }

        private void RefreshText()
        {
            if (_localization == null)
                return;

            if (part1 != null) part1.text = _localization.GetText("about.part1");
            if (part2 != null) part2.text = _localization.GetText("about.part2");
            if (part3 != null) part3.text = _localization.GetText("about.part3");
        }

        private TMP_Text FindText(string childName)
        {
            foreach (var text in GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.name == childName)
                    return text;
            }

            return null;
        }

        private Button FindButton(string childName)
        {
            foreach (var button in GetComponentsInChildren<Button>(true))
            {
                if (button.name == childName)
                    return button;
            }

            return null;
        }
    }
}
