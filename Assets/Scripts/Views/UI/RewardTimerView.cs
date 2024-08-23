using System;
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
		[SerializeField] private TextMeshProUGUI _textMeshProUGUI;

		public void SetTime(TimeSpan timeSpan)
		{
			if (timeSpan.TotalSeconds < 0)
			{
				timeSpan = TimeSpan.Zero;
			}
			string formattedTimeSpan = $"{(int)timeSpan.TotalHours}h {timeSpan.Minutes}m {timeSpan.Seconds}s";

			if (timeSpan.TotalSeconds > 0)
			{
				_textMeshProUGUI.color = _activeColor;
			}
			else
			{
				_textMeshProUGUI.color = _inactiveColor;
			}
			
			_textMeshProUGUI.text = formattedTimeSpan;
		}
	}
}