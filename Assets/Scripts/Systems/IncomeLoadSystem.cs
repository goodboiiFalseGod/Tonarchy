using System;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Services.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class IncomeLoadSystem : CalculateIncomeAfterPause
    {
        public IncomeLoadSystem(IBalanceService balanceService) : base(balanceService)
        {
        }
        
        
        public override void Init(IEcsSystems systems)
        {
            base.Init(systems);
            ApplyIncome();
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