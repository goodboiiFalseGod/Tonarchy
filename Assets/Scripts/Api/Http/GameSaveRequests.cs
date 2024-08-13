using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Requests;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Api.Http.Utils;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Api.Http
{
    public class GameSaveRequests : RequestsBase
    {
        private const string Root = "gamesave";
        private readonly string _uri = UrlBuilder.GetURL();
        private readonly string _getGameSaveInfo = $"{Root}";
        private readonly string _saveGame = $"{Root}";
        private readonly string _updateGameSave = $"{Root}";

        public GameSaveRequests(IMiniAppApi miniApp)
            : base(miniApp) { }

        public async UniTask<object> GetGameSave()
        {
            var url = _uri + _getGameSaveInfo;
            var headers = GetAuthHeader();
            var answer = await Request.Get<object>(url, headers);

            return answer;
        }

        public async UniTask<object> SaveGame(string save)
        {
            var url = _uri + _saveGame;
            var headers = GetAuthHeader();
            var answer = await Request.Post<string, object>(url, save, headers);
            return answer;
        }

        public async UniTask<object> UpdateGameSave(string save)
        {
            var url = _uri + _updateGameSave;
            var headers = GetAuthHeader();
            var answer = await Request.Put<string, object>(url, save, headers);
            return answer;
        }
    }
}
