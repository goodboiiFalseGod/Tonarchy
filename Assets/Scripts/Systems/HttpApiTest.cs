using System.Linq;
using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Api.Http;
using UnityEngine;

namespace Tonarchy.MiniGame.Systems
{
	public class HttpApiTest : IEcsInitSystem
	{
		private UserRequests _userRequests;
		private MapRequests _mapRequests;
		private HeroesRequests _heroesRequests;
		
		public HttpApiTest(UserRequests userRequests, MapRequests mapRequests, HeroesRequests heroesRequests)
		{
			_userRequests = userRequests;
			_mapRequests = mapRequests;
			_heroesRequests = heroesRequests;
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
			await _mapRequests.UpdateHexagon(firstHex);
		}
	}
}