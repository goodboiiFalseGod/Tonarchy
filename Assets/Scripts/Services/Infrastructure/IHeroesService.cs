using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Tonarchy.MiniGame.Api.Http.DTO;

namespace Tonarchy.MiniGame.Services.Infrastructure
{
    public interface IHeroesService
    {
        List<HeroDTO> Heroes { get; }
        UniTask Update(HeroDTO updatedHero);
        HeroDTO FindHero(string id);
    }
}