using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
    public class HttpApiTest : IEcsInitSystem
    {
        private UserRequests _userRequests;
        private GameSaveRequests _gameSaveRequests;

        public HttpApiTest(
            UserRequests userRequests,
            GameSaveRequests gameSaveRequests
        )
        {
            _userRequests = userRequests;
            _gameSaveRequests = gameSaveRequests;
        }

        public void Init(IEcsSystems systems)
        {
            Requests().Forget();
        }

        private async UniTaskVoid Requests()
        {
            var user = await _userRequests.GetUserInfo();
            Debug.Log(JsonConvert.SerializeObject(user));

            var saveGame = await _gameSaveRequests.SaveGame(
                "{ someBool: false, someStr:'Some string value'}"
            );
            /*Debug.Log(JsonConvert.SerializeObject(saveGame));
            var updateGameSave = await _gameSaveRequests.UpdateGameSave(
                "{ someBool: true, someStr:'Some string value'}"
            );
            Debug.Log(JsonConvert.SerializeObject(updateGameSave));
            var gameSave = await _gameSaveRequests.GetGameSave();
            Debug.Log(JsonConvert.SerializeObject(gameSave));*/

            await _userRequests.AddIncome(1000000);

            // Balance tests

            // run requests here
        }
    }
}
