using System;
using Tonarchy.MiniGame.Api.Telegram.DTO;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Api.Telegram.Implementation
{
	public class MiniAppMock : IMiniAppApi
	{
		public IMiniAppButton SettingsButton { get; }

		public MiniAppMock()
		{
			SettingsButton = new SettingsButtonMock();
		}
		
		public string GetInitData()
		{
			return "query_id=AAGdp14MAAAAAJ2nXgwiD-7D&user=%7B%22id%22%3A207529885%2C%22first_name%22%3A%22Kirill%22%2C%22last_name%22%3A%22Sidorov%22%2C%22username%22%3A%22sidorovkv%22%2C%22language_code%22%3A%22ru%22%2C%22allows_write_to_pm%22%3Atrue%7D&auth_date=1719903013&hash=3e6cb48198af1dd5bb824475314c28667c46d91f110025eafe5851f7cf225bba";
		}
		
		public void SetHeaderColor(string color) { }

		public void Expand() { }

		public void Ready() { }
		
		public void SendMessageToBot(MessageForBot message) { }

		public void Close() { }

		public void OnEvent(string eventType, Action eventHandler) { }

		public void OffEvent(string eventType, Action eventHandler) { }

		public void EnableClosingConfirmation() { }

		public void DisableClosingConfirmation() { }
	}
}