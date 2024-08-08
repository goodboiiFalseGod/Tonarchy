using Tonarchy.MiniGame.Core.StateMachine.Infrastructure;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Core.StateMachine.States
{
	public class ClaimNewPackState : IClaimNewPackState
	{
		private ClaimNewPackView _claimNewPackView;

		public ClaimNewPackState(ClaimNewPackView claimNewPackView)
		{
			_claimNewPackView = claimNewPackView;
		}

		public void OnStateEntered()
		{
			_claimNewPackView.gameObject.SetActive(true);
		}

		public void OnStateExit()
		{
			_claimNewPackView.gameObject.SetActive(false);
        }
	}
}