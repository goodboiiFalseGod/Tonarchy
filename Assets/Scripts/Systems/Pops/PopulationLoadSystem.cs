using Leopotam.EcsLite;
using System;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class PopulationLoadSystem : ApplyPopulationAfterPassedTimeBaseSystem
    {
        public PopulationLoadSystem(PopGrowthCongif populationConfig) : base(populationConfig)
        {
        }

        public override void Init(IEcsSystems systems)
        {
            base.Init(systems);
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
