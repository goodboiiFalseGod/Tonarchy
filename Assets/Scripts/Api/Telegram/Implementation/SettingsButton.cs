using System;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Api.Telegram.Implementation
{
	public class SettingsButton : IMiniAppButton
	{
		public event EventHandler OnClick;
		
		private WebGLWrapper _webGLWrapper;
		
		public SettingsButton(WebGLWrapper webGLWrapper)
		{
			_webGLWrapper = webGLWrapper;
			_webGLWrapper.OnSettingsButtonClick += ClickEventHandler;
		}

		public bool IsVisible => Convert.ToBoolean(WebGLInterlayer.SettingsButton_IsVisible());

		public void Show()
		{
			WebGLInterlayer.SettingsButton_Show();
		}

		public void Hide()
		{
			WebGLInterlayer.SettingsButton_Hide();
		}

		private void ClickEventHandler(object sender, EventArgs eventArgs)
		{
			OnClick?.Invoke(sender, eventArgs);
		}
	}
}