using System.Collections.Generic;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Services.Infrastructure;

namespace Tonarchy.MiniGame.Services.Implementation
{
    public class BalanceService : IBalanceService
    {
        private readonly BalanceRequests _balanceRequests;
        
        public List<MaxAoPerHexLvlDTO> MaxAoPerHexLvl { get; }
        public List<AoIncomeCoefficientDTO> AoIncomeCoefficient { get; }
        public List<FilthCooldownDTO> FilthCooldown { get; }
        public List<AoToLvlUpDTO> AoToLvlUp { get; }
        public List<SubjectsToAoDTO> SubjectsToAo { get; }
        public List<HeroStatsDTO> HeroStats { get; }

        public BalanceService(List<MaxAoPerHexLvlDTO> maxAoPerHexLvl, List<AoIncomeCoefficientDTO> aoIncomeCoefficient, List<FilthCooldownDTO> filthCooldown,
            List<AoToLvlUpDTO> aoToLvlUp, List<SubjectsToAoDTO> subjectsToAo, List<HeroStatsDTO> heroStats, BalanceRequests balanceRequests)
        {
            _balanceRequests = balanceRequests;

            MaxAoPerHexLvl = maxAoPerHexLvl;
            AoIncomeCoefficient = aoIncomeCoefficient;
            FilthCooldown = filthCooldown;
            AoToLvlUp = aoToLvlUp;
            SubjectsToAo = subjectsToAo;
            HeroStats = heroStats;
        }
    }
}