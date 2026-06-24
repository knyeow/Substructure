using UnityEngine;

namespace Substructure.UI.Navigation
{
    [RequireComponent(typeof(CanvasGroup))]
    public class PopupView : MonoBehaviour
    {
        [SerializeField] private string popupId;
        [SerializeField] private CanvasGroup canvasGroup;

        public string PopupId => string.IsNullOrWhiteSpace(popupId) ? name : popupId;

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

            SetVisible(false);
        }

        public void SetPopupId(string id)
        {
            popupId = id;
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
