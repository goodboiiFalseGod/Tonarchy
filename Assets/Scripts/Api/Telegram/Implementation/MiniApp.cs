using System;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;

namespace Tonarchy.MiniGame.Api.Telegram.Implementation
{
	public class MiniApp : IMiniAppApi
	{
		public string InitData => WebGLInterlayer.GetInitData();
		public IMiniAppButton SettingsButton { get; }
		public void SetHeaderColor(string color)
		{
			throw new NotImplementedException();
		}

		public void Expand()
		{
			throw new NotImplementedException();
		}

		public void Ready()
		{
			throw new NotImplementedException();
		}

		public void Close()
		{
			throw new NotImplementedException();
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