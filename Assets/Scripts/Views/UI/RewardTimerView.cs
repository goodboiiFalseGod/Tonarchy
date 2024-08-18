using TMPro;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
	public class RewardTimerView : MonoBehaviour
	{
		//public FillColumn FillColumn => _fillColumn;
		public RewardTransitionView RewardTransitionScript => _rewardTransitionView;

		//[SerializeField] private FillColumn _fillColumn;
		[SerializeField] private RewardTransitionView _rewardTransitionView;
		[SerializeField] private Color _activeColor;
		[SerializeField] private Color _inactiveColor;
	}
}