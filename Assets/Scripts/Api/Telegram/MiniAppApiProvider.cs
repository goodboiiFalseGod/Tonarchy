using Tonarchy.MiniGame.Api.Telegram.Implementation;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;
using UnityEngine;

namespace Tonarchy.MiniGame.Api.Telegram
{
	public static class MiniAppApiProvider
	{
		public static IMiniAppApi Create()
		{
#if UNITY_EDITOR
            return new MiniAppMock();
#else
			if(MiniApp.Enable)
			{
				return new MiniApp();
			}
			
			return new MiniAppMock();
#endif
        }
	}
}