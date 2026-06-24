using UnityEngine;

namespace Substructure.UI.Navigation
{
    [RequireComponent(typeof(CanvasGroup))]
    public class ScreenView : MonoBehaviour
    {
        [SerializeField] private string screenId;
        [SerializeField] private bool visibleOnAwake;
        [SerializeField] private CanvasGroup canvasGroup;

        public string ScreenId => string.IsNullOrWhiteSpace(screenId) ? name : screenId;

        protected virtual void Reset()
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        protected virtual void Awake()
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            SetVisible(visibleOnAwake);
        }

        public void SetScreenId(string id)
        {
            screenId = id;
        }

        public virtual void SetVisible(bool visible)
        {
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
            }

            gameObject.SetActive(true);
            canvasGroup.alpha = visible ? 1f : 0f;
            canvasGroup.interactable = visible;
            canvasGroup.blocksRaycasts = visible;

            if (!visible)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
