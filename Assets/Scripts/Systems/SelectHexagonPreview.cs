using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.UI;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
    public class SelectHexagonPreview : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<HexagonPreview> _hexagonPreviewPool;
        private EcsPool<Selected> _selectedPool;
        
        private EcsFilter _clickedPreviewFilter;
        private EcsFilter _selectedPreviewFilter;

        private readonly AcceptDeclineButtonsView _acceptDeclineButtonsView;
        private readonly IncomeViewPool _incomeViewPool;

        public SelectHexagonPreview(AcceptDeclineButtonsView acceptDeclineButtonsView, IncomeViewPool incomeViewPool)
        {
            _acceptDeclineButtonsView = acceptDeclineButtonsView;
            _incomeViewPool = incomeViewPool;
        }

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _selectedPool = world.GetPool<Selected>();
            _hexagonPreviewPool = world.GetPool<HexagonPreview>();

            _clickedPreviewFilter = world.Filter<HexagonPreview>().Inc<Clicked>().End();
            _selectedPreviewFilter = world.Filter<HexagonPreview>().Inc<Selected>().End();

            _acceptDeclineButtonsView.DeclineClicked += ClearSelection;
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int clickedPreviewEntity in _clickedPreviewFilter)
            {
                ClearSelection();

                ref HexagonPreview hexagonPreview = ref _hexagonPreviewPool.Get(clickedPreviewEntity);
                
                hexagonPreview.View.SetSelection(SelectionView.SelectionType.Green);
                hexagonPreview.View.SetTransparency(0.5f);

                _selectedPool.Add(clickedPreviewEntity);

                _acceptDeclineButtonsView.Toggle(true);
                
                HapticFeedback.TriggerHapticFeedback(HapticFeedback.NotificationType.Success);
            }
        }

        private void ClearSelection()
        {
            foreach (int selectedEnity in _selectedPreviewFilter)
            {
                ref HexagonPreview selectedHexagonPreview = ref _hexagonPreviewPool.Get(selectedEnity);

                selectedHexagonPreview.View.SetTransparency(0f);
                selectedHexagonPreview.View.SetSelection(SelectionView.SelectionType.Gold);
                _selectedPool.Del(selectedEnity);
            }
            
            _acceptDeclineButtonsView.Toggle(false);
            _incomeViewPool.HideIncomeSources();
        }
    }
}