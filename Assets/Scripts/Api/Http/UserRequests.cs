using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Requests;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Api.Http.Utils;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;

namespace Tonarchy.MiniGame.Api.Http
{
	public class UserRequests : RequestsBase
	{
		private const string Root = "hero";
		private readonly string _uri = UrlBuilder.GetURL();
		private readonly string _getUserInfo = $"{Root}/";

		public UserRequests(IMiniAppApi miniApp) : base(miniApp) { }
		
		public async UniTask<UserDTO> GetUserInfo()
		{
			var url = _uri + _getUserInfo;
			var headers = GetAuthHeader();
			var answer = await Request.Put<UserDTO>(url, headers);
			return answer.Payload;
		}
	}
}