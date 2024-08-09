using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
	public class RewardCounterView : MonoBehaviour
	{
		public RewardTransitionView RewardTransitionScript => _rewardTransitionView;
		public RecordProgressBarView RecordProgressBarView => _recordProgressBarView;
		
		[SerializeField] private RecordProgressBarView _recordProgressBarView;
		[SerializeField] private RewardTransitionView _rewardTransitionView;
	}
}