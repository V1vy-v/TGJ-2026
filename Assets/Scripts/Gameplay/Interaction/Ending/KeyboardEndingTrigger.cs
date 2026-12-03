using System.Collections;
using System.Collections.Generic;
using Framework.Bootstrap;
using Framework.Services.Localization;
using Framework.Services.SceneFlow;
using Framework.Services.UI;
using Gameplay.Audio;
using Gameplay.Interaction;
using Gameplay.Interaction.Interface;
using Gameplay.Player.Interaction;
using Gameplay.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gameplay.Interaction.Ending
{
    /// <summary>
    /// 结局触发：交互后打开 GameOverOverlay，停留后切回开始界面。
    /// </summary>
    public class KeyboardEndingTrigger : InteractableBehaviour
    {
        [SerializeField] private string promptKey = "interaction.playEnding";
        [SerializeField] private string mainSceneName = "MainScene";

        private bool _playing;

        public override bool CanInteract(PlayerContext ctx)
        {
            return base.CanInteract(ctx) && !_playing;
        }

        public override IReadOnlyList<InteractionOption> GetOptions(PlayerContext ctx)
        {
            if (!CanInteract(ctx))
                return System.Array.Empty<InteractionOption>();

            string prompt = promptKey;

            if (GameRoot.Instance != null)
            {
                var localization = GameRoot.Instance.Services.Get<ILocalizationService>();
                prompt = localization.GetText(promptKey);
            }

            return SingleOption(
                string.IsNullOrEmpty(prompt) ? "End performance" : prompt,
                StartEnding);
        }

        private bool StartEnding(PlayerContext ctx)
        {
            if (_playing || ctx.Player == null)
                return false;

            _playing = true;
            ctx.Player.Interactor.Suspend();
            StartCoroutine(EndingRoutine());
            return true;
        }

        private IEnumerator EndingRoutine()
        {
            var ui = GameRoot.Instance.Services.Get<IUIService>();
            var sceneFlow = GameRoot.Instance.Services.Get<ISceneFlowService>();
            var gameAudio = GameRoot.Instance.Services.TryGet<IGameAudio>(out var audio)
                ? audio
                : null;

            // 冻结场景，但 UI 仍用 unscaled 时间播放。
            Time.timeScale = 0f;
            gameAudio?.PlayBgm(GameBgm.GameOver);
            ui.OpenOverlay<GameOverOverlay>();

            // 跳过触发交互的那一帧，之后等待任意键。
            yield return null;
            while (Keyboard.current == null || !Keyboard.current.anyKey.wasPressedThisFrame)
                yield return null;

            Time.timeScale = 1f;
            ui.Close<GameOverOverlay>();
            sceneFlow.LoadScene(mainSceneName);
        }
    }
}
