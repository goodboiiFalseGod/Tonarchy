using System.Collections.Generic;
using Tonarchy.MiniGame.Api.Http.DTO;

namespace Tonarchy.MiniGame.Services.Infrastructure
{
    public interface IBalanceService
    {
        List<MaxAoPerHexLvlDTO> MaxAoPerHexLvl { get; }
        List<AoIncomeCoefficientDTO> AoIncomeCoefficient { get; }
        List<FilthCooldownDTO> FilthCooldown { get; }
        List<AoToLvlUpDTO> AoToLvlUp { get; }
        List<SubjectsToAoDTO> SubjectsToAo { get; }
        List<HeroStatsDTO> HeroStats { get; }
        List<MaxSubjectsPerHexLvlDTO> MaxSubjectsPerHexLvl { get; }
        
    }
}