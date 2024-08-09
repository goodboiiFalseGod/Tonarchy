using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
	public class RewardTimerView : MonoBehaviour
	{
		public Timer Timer => _timer;
		public RewardTransitionView RewardTransitionScript => _rewardTransitionView;
		
		[SerializeField] private Timer _timer;
		[SerializeField] private RewardTransitionView _rewardTransitionView;

	}
}