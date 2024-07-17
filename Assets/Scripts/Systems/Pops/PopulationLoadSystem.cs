using Leopotam.EcsLite;
using System;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Services.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopulationLoadSystem : ApplyPopulationAfterPassedTimeBaseSystem
    {
        private EcsFilter _filter;
        private EcsPool<Population> _populationPool;
        
        private EcsPool<Level> _levelPool;
        private IBalanceService _balanceService;
        
        public PopulationLoadSystem(PopGrowthCongif populationConfig, IBalanceService balanceService) : base(populationConfig)
        {
            _balanceService = balanceService;
        }

        public override void Init(IEcsSystems systems)
        {
            base.Init(systems);
            EcsWorld world = systems.GetWorld();
            _populationPool = world.GetPool<Population>();
            _levelPool = world.GetPool<Level>();
            _filter = world.Filter<Population>().Inc<Fog>().Inc<Hexagon>().Inc<Level>().End();

            foreach (int HexEntity in _filter)
            {
                ref Population population = ref _populationPool.Get(HexEntity);
                ref Level level = ref _levelPool.Get(HexEntity);
                
                population.Max = _balanceService.MaxSubjectsPerHexLvl[level.Value - 1].MaxSubjects;
            }

            ApplyPopulation();
        }

        protected override float GetTimePassed()
        {
            if (!PlayerPrefs.HasKey("LastEnter"))
            {
                return 0f;
            }

            long lastTime = long.Parse(PlayerPrefs.GetString("LastEnter"));
            return (float) TimeSpan.FromTicks(DateTime.Now.Ticks - lastTime).TotalSeconds;
        }
    }
}
