using Leopotam.EcsLite;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class LoadSystem : IEcsInitSystem
    {
        private EcsFilter _filter;
        private EcsPool<Hexagon> _hexagonPool;
        private EcsPool<Fog> _fogPool;
        private EcsPool<Population> _populationPool;
        private EcsPool<Cooldown> _cooldownPool;
        private EcsPool<FogGrowthData> _fogGrowthDataPool;
        private EcsPool<FogChanged> _fogChangedPool;
        private PopGrowthCongif _popGrowthCongif;

        public LoadSystem(PopGrowthCongif popGrowthCongif)
        {
            _popGrowthCongif = popGrowthCongif;
        }
        public void Init(IEcsSystems systems)
        {
            EcsWorld world = systems.GetWorld();
            _hexagonPool = world.GetPool<Hexagon>();
            _fogPool = world.GetPool<Fog>();
            _fogGrowthDataPool = world.GetPool<FogGrowthData>();
            _cooldownPool = world.GetPool<Cooldown>();
            _populationPool = world.GetPool<Population>();
            _fogChangedPool = world.GetPool<FogChanged>();

            _filter = world.Filter<Hexagon>().Inc<Fog>().End();

            if (!PlayerPrefs.HasKey("Save") || !PlayerPrefs.HasKey("LastEnter"))
            {
                return;
            }    
            Load();
        }

        private void Load()
        {
            string json = PlayerPrefs.GetString("Save");

            PlayerSave playerSave = JsonUtility.FromJson<PlayerSave>(json);

            foreach (int entity in _filter)
            {
                ref Hexagon hex = ref _hexagonPool.Get(entity);
                ref Fog fog = ref _fogPool.Get(entity);
                foreach (HexagonSaveData saveData in playerSave.HexagonsSaveData)
                {
                    if (saveData.Position != hex.Position)
                    {
                        continue;
                    }
                    
                    fog.Progress = saveData.Health.Progress;

                    ref Cooldown cooldown = ref _cooldownPool.Add(entity);
                    cooldown = saveData.Cooldown;
                    
                    ref FogGrowthData fogGrowth = ref _fogGrowthDataPool.Add(entity);
                    fogGrowth = saveData.FogGrowthData;

                    if(saveData.Population.Max != 0 && saveData.Population.Current != 0)
                    {
                        if (_populationPool.Has(entity))
                        {
                            ref Population population = ref _populationPool.Get(entity);
                            population.TimeFromLastTick = saveData.Population.TimeFromLastTick;
                            population.ProgressToNewPop = saveData.Population.ProgressToNewPop;
                            continue;
                        }
                        
                        ref Population population1 = ref _populationPool.Add(entity);
                        population1.TimeFromLastTick = saveData.Population.TimeFromLastTick;
                        population1.ProgressToNewPop = saveData.Population.ProgressToNewPop;
                    }
                }
            }
        }
    }
}
