using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Services.Infrastructure;

namespace Tonarchy.MiniGame.Services.Implementation
{
    public class HeroesService : IHeroesService
    {
        private readonly HeroesRequests _heroesRequests;
        public List<HeroDTO> Heroes { get; }

        public HeroesService(List<HeroDTO> heroes, HeroesRequests heroesRequests)
        {
            _heroesRequests = heroesRequests;
            Heroes = heroes;
        }
        public UniTask Update(HeroDTO updatedHero)
        {
            return _heroesRequests.Update(updatedHero);
        }

        public HeroDTO FindHero(string id)
        {
            return Heroes.Find(x => x.Id.Equals(id));
        }
    }
}