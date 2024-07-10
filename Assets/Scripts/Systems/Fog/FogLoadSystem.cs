using Leopotam.EcsLite;
using System;
using Tonarchy.MiniGame.Constants;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class FogLoadSystem : ApplyFogAfterPassedTimeBaseSystem
    {
        public FogLoadSystem(FogGrowthConfig fogGrowthConfig) : base(fogGrowthConfig)
        {
        }

        public override void Init(IEcsSystems systems)
        {
            base.Init(systems);
            ApplyFog();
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