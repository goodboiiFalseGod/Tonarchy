using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Requests;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Api.Http.Utils;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;

namespace Tonarchy.MiniGame.Api.Http
{
	public class BalanceRequests : RequestsBase
	{
		private const string Root = "balance";
		private readonly string _uri = UrlBuilder.GetURL();
		private readonly string _getTapsToOpen = $"{Root}/tapsToOpen";

		public BalanceRequests(IMiniAppApi miniApp) : base(miniApp) { }
		
		public async UniTask<List<TabsToOpenDTO>> GetTapsToOpen()
		{
			var url = _uri + _getTapsToOpen;
			var headers = GetAuthHeader();
			var answer = await Request.Get<List<TabsToOpenDTO>>(url, headers);
			return answer;
		}
	}
}