using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class LoadSystem : IEcsInitSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Health> _healthPool;
        private EcsPool<Population> _populationPool;
        private EcsPool<Cooldown> _cooldownPool;
        private EcsPool<FogGrowthData> _fogGrowthDataPool;
        private EcsPool<HealthChanged> _healthChangedPool;

        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _healthPool = world.GetPool<Health>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();
            _cooldownPool = world.GetPool<Cooldown>();
            _populationPool = world.GetPool<Population>();
            _healthChangedPool = world.GetPool<HealthChanged>();

            _filter = world.Filter<Hexagon>().Inc<Health>().End();

            if (!PlayerPrefs.HasKey("Save") || !PlayerPrefs.HasKey("LastEnter"))
            {
                return;
            }    
            Load();
        }

        private void Load()
        {
            string json = PlayerPrefs.GetString("Save");
            string lastDate = PlayerPrefs.GetString("LastEnter");

            SaveStruct saveStruct = JsonUtility.FromJson<SaveStruct>(json);

            foreach (int entity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(entity);
                ref Health health = ref _healthPool.Get(entity);
                foreach (var saveData in saveStruct.datas)
                {
                    if (saveData.Position == hex.Position)
                    {
                        health = saveData.Health;

                        ref Cooldown cooldown = ref _cooldownPool.Add(entity);
                        cooldown = saveData.Cooldown;
                        ref FogGrowthData fogGrowth = ref _fogGrowthDataPool.Add(entity);
                        fogGrowth = saveData.FogGrowthData;

                        if(saveData.Population.Max != 0)
                        {
                            ref Population population = ref _populationPool.Add(entity);
                            population = saveData.Population;
                        }

                        _healthChangedPool.Add(entity);
                    }
                }
            }
        }
    }
}
