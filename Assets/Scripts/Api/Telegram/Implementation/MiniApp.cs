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
		public string InitData => WebGLInterlayer.GetInitData();
		public IMiniAppButton SettingsButton { get; }

		public MiniApp()
		{
			Debug.Log(WebGLInterlayer.ApiIsAvailable());
			Debug.Log(Convert.ToBoolean(WebGLInterlayer.ApiIsAvailable()));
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