using System;
using System.Collections.Generic;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Utils;
using Tonarchy.MiniGame.Views;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class DrawHexagonButtonClickInitialize : IEcsInitSystem
    {
        private DrawHexagonsButton _drawHexagonsButton;
        private IncomesSettings _incomesSettings;
        private EcsWorld _world;
        private EcsPool<HexagonPrefabsList> _prefabsListPool;
        private EcsPool<AvailableDraws> _availableDrawsPool;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsFilter _prefabsListFilter;
        private EcsFilter _availableDrawsFilter;
        private EcsFilter _hexagonFilter;

        public DrawHexagonButtonClickInitialize(
            DrawHexagonsButton drawHexagonsButton,
            IncomesSettings incomesSettings
            )
        {
            _drawHexagonsButton = drawHexagonsButton;
            _incomesSettings = incomesSettings;
        }

        public void Init(IEcsSystems systems)
        {
            _world = systems.GetWorld();

            _hexagonPool = _world.GetPool<Hexagon>();
            _prefabsListPool = _world.GetPool<HexagonPrefabsList>();
            _availableDrawsPool = _world.GetPool<AvailableDraws>();
            _prefabsListFilter = _world.Filter<HexagonPrefabsList>().End();
            _availableDrawsFilter = _world.Filter<AvailableDraws>().End();
            _hexagonFilter = _world.Filter<Hexagon>().End();

            _drawHexagonsButton.Clicked += OnDrawClick;
        }

        private void OnDrawClick()
        {
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref var availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);
                var weights = CalculateWeights();
                var pack = CreatePack(weights, _incomesSettings.PackSizeOnOneDraw);

                foreach (var (hexagonPrefab, count) in pack)
                {
                    DeckManipulations.AddToDeck(_world, hexagonPrefab, count);
                }
            }
            
            foreach (int availableDrawsEntity in _availableDrawsFilter)
            {
                ref var availableDraws = ref _availableDrawsPool.Get(availableDrawsEntity);    
                                    
                availableDraws.Value =- 1;
                _drawHexagonsButton.SetAvailableDraw(availableDraws.Value);
            }
        }
        
        private Dictionary<int, float> CalculateWeights()
        {
            var weights = new Dictionary<int, float>(); 

            foreach (int hexagonEntity in _hexagonFilter)
            {
                ref Hexagon hexagon = ref _hexagonPool.Get(hexagonEntity);

                var modifier = hexagon.AppearanceCalculator.Calculate(_world);

                var result = (modifier.baseChance * (1 + modifier.multiplierChance) + modifier.flatChance) *
                             (1 + modifier.totalMultiplierChance);
                Debug.Log(result);
                weights[hexagonEntity] = Math.Clamp(result, 0, float.MaxValue);
            }
            
            return weights;
        }
        
        private Dictionary<HexagonPrefab, int> CreatePack(Dictionary<int, float> weights, int availableDraws)
        {
            var pack = new Dictionary<HexagonPrefab, int>(); 
            for (int i = 0; i < availableDraws; i++)
            {
                var hexagonEntity = WeightedRandom.Get(weights);
                ref var hexagon = ref _hexagonPool.Get(hexagonEntity);
                if (pack.ContainsKey(hexagon.HexagonPrefab))
                {
                    pack[hexagon.HexagonPrefab] += 1;
                }
                else
                {
                    pack[hexagon.HexagonPrefab] = 1;
                }
            }

            return pack;
        }
    }
}