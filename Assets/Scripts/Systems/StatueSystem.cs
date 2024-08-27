using Cysharp.Threading.Tasks;
using Leopotam.EcsLite;
using Tonarchy.MiniGame.Api.Http;
using Tonarchy.MiniGame.Api.Http.DTO;
using Tonarchy.MiniGame.Constants;
using Tonarchy.MiniGame.Views;

namespace Tonarchy.MiniGame.Systems
{
	public class StatueSystem : IEcsInitSystem
	{
		private readonly UserRequests _userRequests;
		private readonly StatueVariants _statueVariants;
		private readonly MapView _mapView;
		private UserDTO _userDto;

		public StatueSystem(
			UserRequests userRequests,
			StatueVariants statueVariants,
			MapView mapView
			)
		{
			_userRequests = userRequests;
			_statueVariants = statueVariants;
			_mapView = mapView;
		}
		
		public void Init(IEcsSystems systems)
		{
			GetUserData().Forget();
		}

		private async UniTask GetUserData()
		{
			_userDto = await _userRequests.GetUserInfo();
			_mapView.UpdateStatue(_statueVariants.variants[_userDto.User.Level]);
		}
	}
}