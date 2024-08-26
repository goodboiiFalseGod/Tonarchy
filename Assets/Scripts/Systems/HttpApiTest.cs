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
        private MapRequests _mapRequests;
        private HeroesRequests _heroesRequests;
        private BalanceRequests _balanceRequests;
        private GameSaveRequests _gameSaveRequests;

        public HttpApiTest(
            UserRequests userRequests,
            MapRequests mapRequests,
            HeroesRequests heroesRequests,
            BalanceRequests balanceRequests,
            GameSaveRequests gameSaveRequests
        )
        {
            _userRequests = userRequests;
            _mapRequests = mapRequests;
            _heroesRequests = heroesRequests;
            _balanceRequests = balanceRequests;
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
            var heroes = await _heroesRequests.GetHeroes();
            Debug.Log(JsonConvert.SerializeObject(heroes));
            var map = await _mapRequests.GetMap();
            Debug.Log(JsonConvert.SerializeObject(map));
            var firstHex = map.FirstOrDefault();
            var firstHero = heroes.FirstOrDefault();
            firstHero.HexagonId = firstHex.Id;
            firstHex.UserId = firstHero.Id;
            await _heroesRequests.Update(firstHero);
            await _mapRequests.UpdateHexagons(new[] { firstHex });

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
            var tapsToOpen = await _balanceRequests.GetTapsToOpen();
            var filthCooldown = await _balanceRequests.GetFilthCooldown();
            var filthAppearSpeed = await _balanceRequests.GetFilthAppearSpeed();
            var tapsToRemoveFilth = await _balanceRequests.GetTapsToRemoveFilth();
            var filthImpactOnSubjects = await _balanceRequests.GetFilthImpactOnSubjects();
            var subjectsIncome = await _balanceRequests.GetSubjectsIncome();
            var maxSubjectsPerHexLvl = await _balanceRequests.GetMaxSubjectsPerHexLvl();
            var aoIncomeCoefficient = await _balanceRequests.GetAoIncomeCoefficient();
            var subjectsToAo = await _balanceRequests.GetSubjectsToAo();
            var maxAoPerHexLvl = await _balanceRequests.GetMaxAoPerHexLvl();
            var aoToLvlUp = await _balanceRequests.GetAoToLvlUp();
            var heroStats = await _balanceRequests.GetHeroStats();

            // run requests here
        }
    }
}
