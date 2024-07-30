using Cysharp.Threading.Tasks;
using System;
using Tonarchy.MiniGame.Api.Telegram.Constants;
using Tonarchy.MiniGame.Api.Telegram.DTO;
using UnityEngine;

namespace Tonarchy.MiniGame.Api.Telegram
{
	public class WebGLWrapper
	{
		public event EventHandler OnSettingsButtonClick; 
		private readonly WebGLCommunicationProtocol _protocol;

		public WebGLWrapper()
		{
			_protocol = new WebGLCommunicationProtocol();
			_protocol.OnEvent += HandleEvent;
			_protocol.StartReceiveCycle().Forget();
		}

		private void HandleEvent(object sender, WebGLEventDTO eventDto)
		{
			switch (eventDto.Id)
			{
				case WebGLEvents.SettingsButtonClick:
					OnSettingsButtonClick?.Invoke(this, EventArgs.Empty);
					return;
			}
		}
		
		public async UniTask<bool> ApiIsAvailable()
		{
			var id = _protocol.GenerateId();
			WebGLInterlayer.ApiIsAvailableAsync(id);

			var answer = await _protocol.WaitForAnswer(id);

			if (answer.Status == WebGLMessageStatus.Success)
			{
				return Convert.ToBoolean(answer.Payload);
			}

			throw new Exception(answer.Payload);
		}

		public UniTask Disconnect()
		{
			_protocol.OnEvent -= HandleEvent;
			_protocol.Disconnect();
			return UniTask.CompletedTask;
		}
	}
}