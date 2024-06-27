using Tonarchy.MiniGame.Api.Telegram.Implementation;
using Tonarchy.MiniGame.Api.Telegram.Infrastructure;

namespace Tonarchy.MiniGame.Api.Telegram
{
	public static class MiniAppApiProvider
	{
		public static IMiniAppApi Create()
		{
			//TODO: Delete after implementing MiniApp
            return new MiniAppMock();

#if UNITY_EDITOR
            return new MiniAppMock();
#else
			return new MiniApp();
#endif
        }
	}
}