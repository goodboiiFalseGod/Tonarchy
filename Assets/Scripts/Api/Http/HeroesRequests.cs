using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Requests;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Api.Http.Utils;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;

namespace Tonarchy.MiniGame.Api.Http
{
    public class HeroesRequests : RequestsBase
    {
        private const string Root = "hero";
        private readonly string _uri = UrlBuilder.GetURL();
        private readonly string _getHeroesListByUser = $"{Root}/";
        private readonly string _updateHero = $@"{Root}/{{0}}";
        private readonly string _getHero = $@"{Root}/{{0}}";

        public HeroesRequests(IMiniAppApi miniApp)
            : base(miniApp) { }

        public async UniTask<List<HeroDTO>> GetHeroes()
        {
            var url = _uri + _getHeroesListByUser;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<HeroDTO>>(url, headers);
            return answer;
        }

        public async UniTask<HeroDTO> GetHeroById(string heroId)
        {
            var url = _uri + string.Format(_getHero, heroId);
            var headers = GetAuthHeader();
            var answer = await Request.Get<HeroDTO>(url, headers);
            return answer;
        }

        public async UniTask<HeroDTO> Update(HeroDTO updatedHero)
        {
            var url = _uri + string.Format(_updateHero, updatedHero.Id);
            var headers = GetAuthHeader();
            var answer = await Request.Put<HeroDTO, HeroDTO>(url, updatedHero, headers);
            return answer;
        }
    }
}
