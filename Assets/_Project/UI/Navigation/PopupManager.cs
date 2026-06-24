using System.Collections.Generic;
using UnityEngine;

namespace Substructure.UI.Navigation
{
    public sealed class PopupManager : MonoBehaviour
    {
        private readonly Dictionary<string, PopupView> popups = new Dictionary<string, PopupView>();

        public void Initialize()
        {
            DiscoverPopups();
        }

        public void DiscoverPopups()
        {
            popups.Clear();
            foreach (var popup in GetComponentsInChildren<PopupView>(true))
            {
                popups[popup.PopupId] = popup;
            }
        }

        public void Show(string popupId)
        {
            if (popups.Count == 0)
            {
                DiscoverPopups();
            }

            if (popups.TryGetValue(popupId, out var popup))
            {
                popup.SetVisible(true);
            }
        }

        public void Hide(string popupId)
        {
            if (popups.Count == 0)
            {
                DiscoverPopups();
            }

            if (popups.TryGetValue(popupId, out var popup))
            {
                popup.SetVisible(false);
            }
        }

        public void HideAll()
        {
            if (popups.Count == 0)
            {
                DiscoverPopups();
            }

            foreach (var popup in popups.Values)
            {
                popup.SetVisible(false);
            }
        }
    }
}
