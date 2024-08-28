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
			return "query_id=AAHSX1QtAgAAANJfVC3MRJgu&user=%7B%22id%22%3A5055471570%2C%22first_name%22%3A%22Art%22%2C%22last_name%22%3A%22Ul%22%2C%22username%22%3A%22jeejor%22%2C%22language_code%22%3A%22ru%22%2C%22allows_write_to_pm%22%3Atrue%7D&auth_date=1724825894&hash=a23a87ee777a0021fb56e6c03da0e3cbd5704c162a4948bd34f1fb96586fdb4e";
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