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
        public ServicesInitializer(MapRequests mapRequests, HeroesRequests heroesRequests, BalanceRequests balanceRequests, UserRequests userRequests)
        {
        }

        /*public async UniTask InitializeServices(DiContainer container)
        {
            container.BindInstance<IMapService>(new MockMapService());
        }*/
    }
}