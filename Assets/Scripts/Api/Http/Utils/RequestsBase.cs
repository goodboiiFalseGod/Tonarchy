using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;

namespace Requests
{
	public abstract class RequestsBase
	{
		protected string Token => _miniApp.GetInitData();
		
		private const string TokenHeaderName = "token";
		private readonly IMiniAppApi _miniApp;

		protected RequestsBase(IMiniAppApi miniApp)
		{
			_miniApp = miniApp;
		}

		protected Dictionary<string, string> GetAuthHeader()
		{
			var headers = new Dictionary<string, string>();
			AddAuthHeader(ref headers);
			return headers;
		}

		private void AddAuthHeader(ref Dictionary<string, string> headers)
		{
			headers.Add(TokenHeaderName, Token);
		}
	}
}