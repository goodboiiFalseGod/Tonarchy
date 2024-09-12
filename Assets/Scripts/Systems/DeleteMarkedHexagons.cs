using System.Linq;
using Components;
using DG.Tweening;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.UI;
using Tonarchy.MiniGame.Views;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class DeleteMarkedHexagons : IEcsInitSystem, IEcsRunSystem
    {
        private readonly HexagonScrollbar _hexagonScrollbar;
        private readonly AOAdjencyView _aoAdjencyView;
        private readonly MapConfig _mapConfig;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<GridUpdated> _gridUpdatedPool;
        private EcsPool<Tags> _tagsPool;
        private EcsFilter _heldHexagonFilter;
        private EcsFilter _deleteHexagonFilter;
        private EcsWorld _world;

        public DeleteMarkedHexagons(HexagonScrollbar hexagonScrollbar, AOAdjencyView aoAdjencyView, MapConfig mapConfig)
        {
            _hexagonScrollbar = hexagonScrollbar;
            _aoAdjencyView = aoAdjencyView;
            _mapConfig = mapConfig;
        }
        
        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _tagsPool = _world.GetPool<Tags>();
            _hexagonPool = _world.GetPool<Hexagon>();
            _gridUpdatedPool = _world.GetPool<GridUpdated>();
            _heldHexagonFilter = _world.Filter<Hexagon>().Inc<Held>().End();
            _deleteHexagonFilter = _world.Filter<Hexagon>().Inc<Delete>().End();
        }

        public void Run(IEcsSystems systems)
        {
            Delete(_heldHexagonFilter, true);
            Delete(_deleteHexagonFilter, false);
        }

        private void Delete(EcsFilter filter, bool cahsback)
        {
            foreach (int heldHexagonEntity in filter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(heldHexagonEntity);

                HexagonView hexagonView = hexagon.View;
                
                SpawnNewHexagon._positionView[hexagon.Position].Remove(hexagonView);

                if (SpawnNewHexagon._positionView[hexagon.Position].Count() == 1)
                {
                    SpawnNewHexagon._positionView[hexagon.Position].FirstOrDefault().ToggleDecorations(true);
                }
                
                DeleteHexagon(hexagonView, hexagon.HexagonPrefab);

                if (cahsback)
                {
                    DeckManipulations<DeckItem>.AddToDeck(_world, hexagon.HexagonPrefab, 1);

                    ref Tags tags = ref _tagsPool.Get(heldHexagonEntity);
                    if (tags.TagList.Contains("Building"))
                    {
                        _hexagonScrollbar.SetSelection(hexagon.HexagonPrefab);
                    }
                    
                    _aoAdjencyView.AnimateDecrease(hexagon.HexagonPrefab);
                    
                    HapticFeedback.TriggerHapticFeedback(HapticFeedback.NotificationType.Success);
                }

                int newEntity = _world.NewEntity();
                _gridUpdatedPool.Add(newEntity);
                
                _world.DelEntity(heldHexagonEntity);
            }
        }
        
        public void DeleteHexagon(HexagonView hexagonView, HexagonPrefab hexagonPrefab)
        {
            Vector3 endPosition =
                Camera.main.ScreenToWorldPoint(_hexagonScrollbar.Elements[hexagonPrefab].transform.position);
            
            Sequence seq = DOTween.Sequence();
            seq.Append(hexagonView.transform.DOScale(0.5f, 0.4f));
            seq.Join(hexagonView.transform.DOMove(endPosition, 0.4f));
            seq.Append(_hexagonScrollbar.Elements[hexagonPrefab].transform.DOScale(1.5f, 0.2f));
            seq.Append(_hexagonScrollbar.Elements[hexagonPrefab].transform.DOScale(1f, 0.2f));

            seq.onComplete += () =>
            {
                hexagonView.DestroySelf();
            };
        }
    }
}