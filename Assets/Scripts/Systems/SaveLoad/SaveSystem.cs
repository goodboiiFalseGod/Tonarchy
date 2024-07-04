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
        private EcsPool<Fog> _fogPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _populationsPool = world.GetPool<Population>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();
            _cooldownPool = world.GetPool<Cooldown>();
            _fogPool = world.GetPool<Fog>();

            _filter = world.Filter<Hexagon>().Inc<FogGrowthData>().Inc<Cooldown>().Inc<Fog>().End();
            
            Debug.Log(PlayerPrefs.GetString("Save"));
        }

        public void Run(IEcsSystems systems)
        {
            if(_filter.GetEntitiesCount() < 1 ) return;

            PlayerSave saveStruct = new()
            {
                HexagonsSaveData = new System.Collections.Generic.List<HexagonSaveData>()
            };

            foreach(int entity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(entity);
                ref FogGrowthData fogGrowthData = ref _fogGrowthDataPool.Get(entity);
                ref Cooldown cooldown = ref _cooldownPool.Get(entity);
                ref Fog fog = ref _fogPool.Get(entity);

                HexagonSaveData saveData = new HexagonSaveData
                {
                    FogGrowthData = fogGrowthData,
                    Position = hex.Position,
                    Health = fog,
                    Cooldown = cooldown
                };

                if(_populationsPool.Has(entity))
                {
                    ref Population population = ref _populationsPool.Get(entity);
                    saveData.Population = population;
                }

                saveStruct.HexagonsSaveData.Add(saveData);
            }

            string json = JsonUtility.ToJson(saveStruct);
            PlayerPrefs.SetString("Save", json);
            string lastEnterDate = DateTime.Now.Ticks.ToString();
            PlayerPrefs.SetString("LastEnter", lastEnterDate);
        }
    }
}
