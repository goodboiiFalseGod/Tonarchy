using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
	public class LevelSystem : IEcsInitSystem
	{
		private readonly UserRequests _userRequests;
		private readonly LevelView _levelView;
		private UserDTO _userDto;

		public LevelSystem(
			UserRequests userRequests,
			MapView mapView, LevelView levelView)
		{
			_userRequests = userRequests;
			_levelView = levelView;
		}
		
		public void Init(IEcsSystems systems)
		{
			GetUserData().Forget();
		}

		private async UniTask GetUserData()
		{
			_userDto = await _userRequests.GetUserInfo();
			_levelView.SetLevel(_userDto.User.Level);
		}
	}
}