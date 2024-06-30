using Leopotam.EcsLite;
using System;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class SaveSystem : IEcsInitSystem, IEcsRunSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Population> _populationsPool;
        private EcsPool<FogGrowthData> _fogGrowthDataPool;
        private EcsPool<Cooldown> _cooldownPool;
        private EcsPool<Health> _healthPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _populationsPool = world.GetPool<Population>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();
            _cooldownPool = world.GetPool<Cooldown>();
            _healthPool = world.GetPool<Health>();

            _filter = world.Filter<Hexagon>().Inc<FogGrowthData>().Inc<Cooldown>().Inc<Health>().End();
        }

        public void Run(IEcsSystems systems)
        {
            if(_filter.GetEntitiesCount() < 1 ) return;

            PlayerSave playerSave;
            playerSave.HexagonsSaveData = new System.Collections.Generic.List<HexagonSaveData>();

            foreach(int entity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(entity);
                ref FogGrowthData fogGrowthData = ref _fogGrowthDataPool.Get(entity);
                ref Cooldown cooldown = ref _cooldownPool.Get(entity);
                ref Health health = ref _healthPool.Get(entity);

                HexagonSaveData hexagonSaveData = new HexagonSaveData();
                hexagonSaveData.FogGrowthData = fogGrowthData;
                hexagonSaveData.Position = hex.Position;
                hexagonSaveData.Health = health;
                hexagonSaveData.Cooldown = cooldown;

                if(_populationsPool.Has(entity))
                {
                    ref Population population = ref _populationsPool.Get(entity);
                    hexagonSaveData.Population = population;
                }

                playerSave.HexagonsSaveData.Add(hexagonSaveData);
            }

            string json = JsonUtility.ToJson(playerSave);
            PlayerPrefs.SetString("Save", json);
            string lastEnterDate = DateTime.Now.Ticks.ToString();
            PlayerPrefs.SetString("LastEnter", lastEnterDate);
        }
    }
}
