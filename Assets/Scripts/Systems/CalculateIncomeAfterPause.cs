using System;
using Leopotam.EcsLite;
using SevenBoldPencil.EasyEvents;
using Tonarchy.MiniGame.Components;
using Tonarchy.MiniGame.Services.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class CalculateIncomeAfterPause : CalculateIncomeAfterPassedTime, IEcsRunSystem
    {
        public CalculateIncomeAfterPause(IBalanceService balanceService) : base(balanceService)
        {
            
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
        
        public void Run(IEcsSystems systems)
        {
            EventsBus eventsBus = systems.GetShared<SharedData>().EventsBus;
            
            if (!eventsBus.HasEventSingleton(out ApplicationPaused eventBody))
            {
                return;
            }

            if (eventBody.Paused)
            {
                return;
            }

            ApplyIncome();
        }
    }
}