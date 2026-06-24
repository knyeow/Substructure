using System.Collections;
using Substructure.Core.Services;
using Substructure.Localization;
using TMPro;
using UnityEngine;

namespace Substructure.UI.Components
{
    public sealed class ToastView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text messageLabel;
        [SerializeField] private float visibleSeconds = 1.6f;

        private Coroutine routine;

        private void Awake()
        {
            HideImmediate();
        }

        public void ShowKey(string localizationKey)
        {
            var message = localizationKey;
            if (ServiceRegistryLocator.HasCurrent &&
                ServiceRegistryLocator.Current.TryGet<ILocalizationService>(out var localization))
            {
                message = localization.Localize(localizationKey);
            }

            Show(message);
        }

        public void Show(string message)
        {
            if (messageLabel != null)
            {
                messageLabel.text = message;
            }

            if (routine != null)
            {
                StopCoroutine(routine);
            }

            routine = StartCoroutine(ShowRoutine());
        }

        private IEnumerator ShowRoutine()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            canvasGroup.alpha = 1f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            yield return new WaitForSecondsRealtime(visibleSeconds);
            HideImmediate();
        }

        private void HideImmediate()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }
}
