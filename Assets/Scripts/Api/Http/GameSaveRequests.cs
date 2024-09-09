using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Requests;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Api.Http.Utils;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using Tonarchy.MiniGame.UI;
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
        private ConnectionErrorView _connectionErrorView;

        public GameSaveRequests(IMiniAppApi miniApp, ConnectionErrorView connectionErrorView)
            : base(miniApp)
        {
            _connectionErrorView = connectionErrorView;
        }

        public async UniTask<string> GetGameSave()
        {
            var url = _uri + _getGameSaveInfo;
            var headers = GetAuthHeader();
            var answer = await Request.Get<GameSaveDTO>(url, _connectionErrorView, headers);

            return answer.State;
        }
        
        public async UniTask<string> TryGetGameSave()
        {
            var url = _uri + _getGameSaveInfo;
            var headers = GetAuthHeader();

            try
            {
                var answer = await Request.Get<GameSaveDTO>(url, _connectionErrorView, headers);
                return answer.State;
            }
            catch (Exception e)
            {
                return "empty";
            }
        }

        public async UniTask<string> SaveGame(string save)
        {
            var url = _uri + _saveGame;
            var headers = GetAuthHeader();
            var answer = await Request.Post<string, GameSaveDTO>(url, save, _connectionErrorView, headers);
            return answer.State;
        }
    }
}
