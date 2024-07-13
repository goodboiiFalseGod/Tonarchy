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

        public ServicesInitializer(MapRequests mapRequests, HeroesRequests heroesRequests)
        {
            _heroesRequests = heroesRequests;
            _mapRequests = mapRequests;
        }

        public async UniTask InitializeServices(DiContainer container)
        {
            UniTask<List<HexagonDTO>> getMapTask = _mapRequests.GetMap();
            UniTask<List<HeroDTO>> getHeroesTask = _heroesRequests.GetHeroes();

            (List<HexagonDTO> map, 
            List<HeroDTO> heroes) 
            whenAll = await UniTask.WhenAll(
            getMapTask,
            getHeroesTask);

            container.BindInstance<IMapService>(new MapService(whenAll.map, _mapRequests));
            container.BindInstance<IHeroesService>(new HeroesService(whenAll.heroes, _heroesRequests));
        }
    }
}