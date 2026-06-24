using System.Collections.Generic;
using Substructure.Core.Events;
using Substructure.Core.Services;
using UnityEngine;

namespace Substructure.UI.Navigation
{
    public sealed class ScreenManager : MonoBehaviour
    {
        [SerializeField] private string initialScreenId = "loading";

        private readonly Dictionary<string, ScreenView> screens = new Dictionary<string, ScreenView>();
        private IEventBus eventBus;

        public string CurrentScreenId { get; private set; }

        public void Initialize(ServiceRegistry registry)
        {
            registry?.TryGet(out eventBus);
            DiscoverScreens();
        }

        public void DiscoverScreens()
        {
            screens.Clear();
            foreach (var screen in GetComponentsInChildren<ScreenView>(true))
            {
                screens[screen.ScreenId] = screen;
            }
        }

        public void ShowInitial()
        {
            Show(initialScreenId);
        }

        public void Show(string screenId)
        {
            if (string.IsNullOrWhiteSpace(screenId))
            {
                return;
            }

            if (screens.Count == 0)
            {
                DiscoverScreens();
            }

            foreach (var pair in screens)
            {
                pair.Value.SetVisible(pair.Key == screenId);
            }

            CurrentScreenId = screenId;
            eventBus?.Publish(new ScreenChangedSignal(screenId));
        }

        public bool TryGet(string screenId, out ScreenView screen)
        {
            if (screens.Count == 0)
            {
                DiscoverScreens();
            }

            return screens.TryGetValue(screenId, out screen);
        }
    }
}
