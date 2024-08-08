using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Components.Events;
using Tonarchy.MiniGame.Core.StateMachine;
using Tonarchy.MiniGame.UI;
namespace Tonarchy.MiniGame.Systems
{
    public class ClaimModalSystem : IEcsRunSystem, IEcsInitSystem, IEcsDestroySystem
    {
        private EcsFilterInject<Inc<ClaimModalOpened>> _claimModalOpenedFilter;
        private EcsFilterInject<Inc<ClaimItem>> _claimItemFilter;
        private EcsPoolInject<ClaimItem> _claimItemPool;
        private ClaimNewPackView _claimNewPackView;
        private EcsWorldInject _ecsWorldInject;
        private StateRequester _stateRequester;

        public ClaimModalSystem(
            ClaimNewPackView claimNewPackView,
            StateRequester stateRequester
            )
        {
            _claimNewPackView = claimNewPackView;
            _stateRequester = stateRequester;
        }
        
        public void Init(IEcsSystems systems)
        {
            _claimNewPackView.HexScrollbar.Initialize(systems.GetWorld());
            _claimNewPackView.ClaimButton.onClick.AddListener(HandleClaim);
        }

        private void HandleClaim()
        {
            foreach (int deckItemEntity in _claimItemFilter.Value)
            {
                ref var claimItem = ref _claimItemPool.Value.Get(deckItemEntity);
                DeckManipulations<DeckItem>.AddToDeck(_ecsWorldInject.Value, claimItem.HexagonPrefab, claimItem.Count);
                claimItem.Count = 0;
            }
            _stateRequester.GoToState(StateTrigger.Main);
        }

        public void Run(IEcsSystems systems)
        {
            foreach (var eventEntity in _claimModalOpenedFilter.Value)
            {
                _claimNewPackView.HexScrollbar.UpdateHexagons();
            }
        }

        public void Destroy(IEcsSystems systems)
        {
            _claimNewPackView.ClaimButton.onClick.RemoveListener(HandleClaim);
        }
    }
}