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
	public class HeroesRequests : RequestsBase
	{
		private const string Root = "hero";
		private readonly string _uri = UrlBuilder.GetURL();
		private readonly string _getHeroesListByUser = $"{Root}/";

		public HeroesRequests(IMiniAppApi miniApp) : base(miniApp) { }
		
		public async UniTask<List<HeroDTO>> GetHeroes()
		{
			var url = _uri + _getHeroesListByUser;
			Debug.Log(url);
			var headers = GetAuthHeader();
			Debug.Log(JsonConvert.SerializeObject(headers));
			var answer = await Request.Get<List<HeroDTO>>(url, headers);
			Debug.Log(answer.Message);
			return answer.Payload;
		}
	}
}