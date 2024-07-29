using Cysharp.Threading.Tasks;
using System.Linq;
using System;
using System.Numerics;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Api.Telegram.Constants;

namespace Tonarchy.MiniGame.Api.Telegram
{
	public class WebGLWrapper
	{
		private readonly WebGLCommunicationProtocol _protocol;

		public WebGLWrapper()
		{
			_protocol = new WebGLCommunicationProtocol();
			_protocol.StartReceiveCycle().Forget();
		}

		public UniTask Disconnect(bool waitForNewSession = true)
		{
			_protocol.Disconnect();
			return UniTask.CompletedTask;
		}

		public async UniTask SetHeaderColor(string color)
		{
			var id = _protocol.GenerateId();
			WebGLInterlayer.SetHeaderColor(color);

			var answer = await _protocol.WaitForAnswer(id);

			if (answer.status == WebGLMessageStatus.Success)
			{
				return;
			}

			throw new Exception(answer.payload);
		}
	}
}