using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;

namespace Tonarchy.MiniGame.Systems
{
    public class SelectHexagonPreview : IEcsInitSystem, IEcsRunSystem
    {
        private EcsPool<HexagonPreview> _hexagonPreviewPool;
        private EcsPool<Selected> _selectedPool;
        
        private EcsFilter _clickedPreviewFilter;
        private EcsFilter _selectedPreviewFilter;
        
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();

            _selectedPool = world.GetPool<Selected>();
            _hexagonPreviewPool = world.GetPool<HexagonPreview>();

            _clickedPreviewFilter = world.Filter<HexagonPreview>().Inc<Clicked>().End();
            _selectedPreviewFilter = world.Filter<HexagonPreview>().Inc<Selected>().End();
        }

        public void Run(IEcsSystems systems)
        {
            foreach (int clickedPreviewEntity in _clickedPreviewFilter)
            {
                
                foreach (int selectedEnity in _selectedPreviewFilter)
                {
                    ref HexagonPreview selectedHexagonPreview = ref _hexagonPreviewPool.Get(selectedEnity);
                    
                    selectedHexagonPreview.View.SetTransparency(0.2f);

                    _selectedPool.Del(selectedEnity);
                }

                ref HexagonPreview hexagonPreview = ref _hexagonPreviewPool.Get(clickedPreviewEntity);
                
                hexagonPreview.View.SetTransparency(1f);

                _selectedPool.Add(clickedPreviewEntity);

            }
        }
    }
}