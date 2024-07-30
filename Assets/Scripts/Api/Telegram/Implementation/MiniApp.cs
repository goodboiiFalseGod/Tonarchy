using System;
using Newtonsoft.Json;
using Tonarchy.MiniGame.Api.Telegram.DTO;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Api.Telegram.Implementation
{
	public class MiniApp : IMiniAppApi
	{
		public static bool Enable => Convert.ToBoolean(WebGLInterlayer.ApiIsAvailable());
		
		public IMiniAppButton SettingsButton { get; }

		private WebGLWrapper _webGLWrapper;

		public MiniApp()
		{
			_webGLWrapper = new WebGLWrapper();
			SettingsButton = new SettingsButton(_webGLWrapper);
		}

		public string GetInitData()
		{
			return WebGLInterlayer.GetInitData();
		}

		public void SetHeaderColor(string color)
		{
			WebGLInterlayer.SetHeaderColor(color);
		}

		public void Expand()
		{
			WebGLInterlayer.ExpandApp();
		}

		public void Ready()
		{
			WebGLInterlayer.SetReady();
		}

		public void Close()
		{
			WebGLInterlayer.CloseApp();
		}
		
		public void SendMessageToBot(MessageForBot message)
		{
			var serializedMessage = JsonConvert.SerializeObject(message);
			WebGLInterlayer.SendMessageToBot(serializedMessage);
		}

		public void OnEvent(string eventType, Action eventHandler)
		{
			throw new NotImplementedException();
		}

		public void OffEvent(string eventType, Action eventHandler)
		{
			throw new NotImplementedException();
		}

		public void EnableClosingConfirmation()
		{
			throw new NotImplementedException();
		}

		public void DisableClosingConfirmation()
		{
			throw new NotImplementedException();
		}
	}
}