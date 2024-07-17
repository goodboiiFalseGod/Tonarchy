using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Services.Implementation;
using Tonarchy.MiniGame.Services.Infrastructure;
using Zenject;

namespace Tonarchy.MiniGame
{
    public class ServicesInitializer
    {
        private readonly MapRequests _mapRequests;
        private readonly HeroesRequests _heroesRequests;
        private readonly BalanceRequests _balanceRequests;
        private readonly UserRequests _userRequests;
        public ServicesInitializer(MapRequests mapRequests, HeroesRequests heroesRequests, BalanceRequests balanceRequests, UserRequests userRequests)
        {
            _heroesRequests = heroesRequests;
            _mapRequests = mapRequests;
            _balanceRequests = balanceRequests;
            _userRequests = userRequests;
        }

        public async UniTask InitializeServices(DiContainer container)
        {
            UniTask<List<HexagonDTO>> getMapTask = _mapRequests.GetMap();
            UniTask<List<HeroDTO>> getHeroesTask = _heroesRequests.GetHeroes();

            (List<HexagonDTO> map, List<HeroDTO> heroes) whenAll = await UniTask.WhenAll(
                getMapTask,
                getHeroesTask
            );

            UniTask<List<MaxAoPerHexLvlDTO>> getMaxAoPerHexLvlTask = _balanceRequests.GetMaxAoPerHexLvl();
            UniTask<List<AoIncomeCoefficientDTO>> AoIncomeCoefficient = _balanceRequests.GetAoIncomeCoefficient();
            UniTask<List<FilthCooldownDTO>> FilthCooldown = _balanceRequests.GetFilthCooldown();
            UniTask<List<AoToLvlUpDTO>> AoToLvlUp = _balanceRequests.GetAoToLvlUp();
            UniTask<List<SubjectsToAoDTO>> SubjectsToAo = _balanceRequests.GetSubjectsToAo();
            UniTask<List<HeroStatsDTO>> HeroStats = _balanceRequests.GetHeroStats();
            UniTask<List<MaxSubjectsPerHexLvlDTO>> maxSubjects = _balanceRequests.GetMaxSubjectsPerHexLvl();

            (List<MaxAoPerHexLvlDTO> maxAo,
                List<AoIncomeCoefficientDTO> aoIncomeCoefficient,
                List<FilthCooldownDTO> FilthCooldown,
                List<AoToLvlUpDTO> aoToLvlUpDtos,
                List<SubjectsToAoDTO> subjectsToAoDtos,
                List<HeroStatsDTO> heroStatsDtos,
                List<MaxSubjectsPerHexLvlDTO> maxSubjectsPerHexLvlDtos)
                whenAllBalance = await UniTask.WhenAll(
                    getMaxAoPerHexLvlTask, 
                    AoIncomeCoefficient,
                    FilthCooldown,
                    AoToLvlUp,
                    SubjectsToAo,
                    HeroStats,
                    maxSubjects);

            container.BindInstance<IMapService>(new MapService(whenAll.map, _mapRequests));
            container.BindInstance<IHeroesService>(new HeroesService(whenAll.heroes, _heroesRequests));
            container.BindInstance<IBalanceService>(new BalanceService(whenAllBalance.maxAo,
                whenAllBalance.aoIncomeCoefficient, whenAllBalance.FilthCooldown,
                whenAllBalance.aoToLvlUpDtos, whenAllBalance.subjectsToAoDtos, whenAllBalance.maxSubjectsPerHexLvlDtos, whenAllBalance.heroStatsDtos));
            container.BindInstance<IUserService>(new UserService(_userRequests));
        }
    }
}