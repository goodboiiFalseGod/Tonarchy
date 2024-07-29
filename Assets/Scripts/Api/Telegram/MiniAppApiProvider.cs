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
			Debug.Log("------------ 1 -----------");
            return new MiniAppMock();
#else
			Debug.Log("------------ 2 -----------");
			if(MiniApp.Enable)
			{
				Debug.Log(MiniApp.Enable);
				Debug.Log("------------ 3 -----------");
				return new MiniApp();
			}
			
			Debug.Log("------------ 4 -----------");

			return new MiniAppMock();
#endif
        }
	}
}