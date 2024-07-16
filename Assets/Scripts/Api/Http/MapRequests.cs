using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Requests;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Api.Http.Utils;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;

namespace Tonarchy.MiniGame.Api.Http
{
    public class MapRequests : RequestsBase
    {
        private const string Root = "map";
        private readonly string _uri = UrlBuilder.GetURL();
        private readonly string _getMapByUser = $"{Root}/";
        private readonly string _getHexagon = $@"{Root}/{{0}}";
        private readonly string _withdrawIncome = $@"{Root}/withdraw/{{0}}";
        private readonly string _levelUpHex = $@"{Root}/lvlup/{{0}}";

        public MapRequests(IMiniAppApi miniApp)
            : base(miniApp) { }

        public async UniTask<List<HexagonDTO>> GetMap()
        {
            var url = _uri + _getMapByUser;
            var headers = GetAuthHeader();
            var answer = await Request.Get<List<HexagonDTO>>(url, headers);
            return answer;
        }

        public async UniTask<HexagonDTO> GetMapById(string hexId)
        {
            var url = _uri + string.Format(_getHexagon, hexId);
            var headers = GetAuthHeader();
            var answer = await Request.Get<HexagonDTO>(url, headers);
            return answer;
        }
        
        public async UniTask<HexagonDTO> WithdrawIncome(string hexId)
        {
            var url = _uri + string.Format(_withdrawIncome, hexId);
            var headers = GetAuthHeader();
            var answer = await Request.Post<HexagonDTO>(url, headers);
            return answer;
        }
        
        public async UniTask<HexagonDTO> LevelUp(string hexId)
        {
            var url = _uri + string.Format(_levelUpHex, hexId);
            var headers = GetAuthHeader();
            var answer = await Request.Post<HexagonDTO>(url, headers);
            return answer;
        }

        public async UniTask<HexagonDTO[]> UpdateHexagons(HexagonDTO[] updatedHexagons)
        {
            var url = _uri + _getMapByUser;
            var headers = GetAuthHeader();
            var answer = await Request.Put<HexagonDTO[], HexagonDTO[]>(url, updatedHexagons, headers);
            return answer;
        }
    }
}
