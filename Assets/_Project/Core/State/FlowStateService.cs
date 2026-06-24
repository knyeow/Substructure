using Substructure.Core.Events;
using Substructure.Core.Services;

namespace Substructure.Core.State
{
    public static class AppFlowStates
    {
        public const string ColdStart = "cold-start";
        public const string Loading = "loading";
        public const string MainMenu = "main-menu";
        public const string Gameplay = "gameplay";
        public const string Paused = "paused";
    }

    public interface IFlowStateService
    {
        string CurrentState { get; }
        void ChangeState(string nextState);
    }

    public sealed class FlowStateService : GameServiceBase, IFlowStateService
    {
        private IEventBus eventBus;

        public override int Priority => -900;
        public string CurrentState { get; private set; } = AppFlowStates.ColdStart;

        protected override void OnInitialize(ServiceRegistry registry)
        {
            registry.TryGet(out eventBus);
        }

        public void ChangeState(string nextState)
        {
            if (string.IsNullOrWhiteSpace(nextState) || CurrentState == nextState)
            {
                return;
            }

            var previous = CurrentState;
            CurrentState = nextState;
            eventBus?.Publish(new FlowStateChangedSignal(previous, CurrentState));
        }
    }
}
