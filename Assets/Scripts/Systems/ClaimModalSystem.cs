using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Components.Events;
using Tonarchy.MiniGame.Core.StateMachine;
using Tonarchy.MiniGame.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.Systems
{
    public class ClaimModalSystem : IEcsRunSystem, IEcsInitSystem, IEcsDestroySystem
    {
        private const float MovementDuration = 0.5f;
        private const float ScaleDuration = 0.2f;
        private readonly Vector3 _startScaleState = new (1.2f, 1.2f, 0);
        private readonly Vector3 _finishScaleState = new (1f, 1f, 0);
        
        private EcsFilterInject<Inc<ClaimModalOpened>> _claimModalOpenedFilter;
        private EcsFilterInject<Inc<ClaimItem>> _claimItemFilter;
        private EcsPoolInject<ClaimItem> _claimItemPool;
        private ClaimNewPackView _claimNewPackView;
        private HexagonScrollbar _hexagonScrollbar;
        private EcsWorldInject _ecsWorldInject;
        private StateRequester _stateRequester;

        public ClaimModalSystem(
            ClaimNewPackView claimNewPackView,
            HexagonScrollbar hexagonScrollbar,
            StateRequester stateRequester
            )
        {
            _claimNewPackView = claimNewPackView;
            _stateRequester = stateRequester;
            _hexagonScrollbar = hexagonScrollbar;
        }
        
        public void Init(IEcsSystems systems)
        {
            _claimNewPackView.HexScrollbar.Initialize(systems.GetWorld());
            _claimNewPackView.ClaimButton.onClick.AddListener(HandleClaim);
        }

        private void HandleClaim()
        {
            var pack = new List<HexagonPrefab>();
            foreach (int deckItemEntity in _claimItemFilter.Value)
            {
                ref var claimItem = ref _claimItemPool.Value.Get(deckItemEntity);
                if (claimItem.Count > 0)
                {
                    pack.Add(claimItem.HexagonPrefab);
                }

                DeckManipulations<DeckItem>.AddToDeck(_ecsWorldInject.Value, claimItem.HexagonPrefab, claimItem.Count);
                claimItem.Count = 0;
            }
            MovePackToBar(pack);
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

        private void MovePackToBar(List<HexagonPrefab> newPack)
        {
            var movementMap = CollectMovementMap(newPack);
            var initialPositions = movementMap.Select(entry => entry.Key.position).ToList();

            var sequence = DOTween.Sequence();
            foreach (var (claimTransform, barTransform) in movementMap)
            {
                MaskableGraphic maskableGraphic = claimTransform.GetComponent<MaskableGraphic>();

                if (maskableGraphic != null)
                {
                    maskableGraphic.maskable = false;
                }
                
                sequence.Join(claimTransform.DOMove(barTransform.position, MovementDuration));
            }

            var barTransforms = movementMap.Values.ToList();
            ScaleBarItems(barTransforms, sequence, _startScaleState);
            ScaleBarItems(barTransforms, sequence, _finishScaleState);

            sequence.onComplete = () =>
            {
                foreach (var (claimTransform, barTransform) in movementMap)
                {
                    MaskableGraphic maskableGraphic = claimTransform.GetComponent<MaskableGraphic>();

                    if (maskableGraphic != null)
                    {
                        maskableGraphic.maskable = true;
                    }
                }
                
                _stateRequester.GoToState(StateTrigger.Main);
                ReturnToInitPositions(movementMap, initialPositions);
            };
        }

        private void ScaleBarItems(List<Transform> barTransforms, Sequence sequence, Vector3 scaleTo)
        {
            for (var i = 0; i < barTransforms.Count; i++)
            {
                if (i == 0)
                {
                    sequence.Append(barTransforms[i].DOScale(scaleTo, ScaleDuration));
                }
                else
                {
                    sequence.Join(barTransforms[i].DOScale(scaleTo, ScaleDuration));
                }
            }
        }

        private void ReturnToInitPositions(Dictionary<Transform, Transform> movementMap, List<Vector3> initialPositions)
        {
            var claimTransforms = movementMap.Keys.ToList();
            for (var i = 0; i < movementMap.Count; i++)
            {
                claimTransforms[i].position = initialPositions[i];
            }
        }

        private Dictionary<Transform, Transform> CollectMovementMap(List<HexagonPrefab> newPack)
        {
            var claimElements = _claimNewPackView.HexScrollbar.Elements
                .Where(element => newPack.Contains(element.Key))
                .Select(element => element.Value).ToList();
            var barElements = _hexagonScrollbar.Elements.Select(element => element.Value).ToList();
            var claimPrefabs = _claimNewPackView.HexScrollbar.Elements
                .Where(element => newPack.Contains(element.Key))
                .Select(element => element.Key).ToList();
            var barPrefabs = _hexagonScrollbar.Elements.Select(element => element.Key).ToList();
            var movementMap = new Dictionary<Transform, Transform>();
            
            for (int i = 0; i < claimPrefabs.Count(); i++)
            {
                var index = barPrefabs.IndexOf(claimPrefabs[i]);
                if (index > -1)
                {
                    var startPosition = claimElements[i].transform;
                    var finishPosition = barElements[index].transform;
                    movementMap.Add(startPosition, finishPosition);
                }
            }
            return movementMap;
        }
    }
}