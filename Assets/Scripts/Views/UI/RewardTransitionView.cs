using DG.Tweening;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
	public class RewardTransitionView : MonoBehaviour
	{
		[SerializeField] private GameObject _startObject;
		[SerializeField] private GameObject _endObject;
		[SerializeField] private GameObject _rewardPrefab;
		[SerializeField] private float _duration;
		private GameObject _reward;

		private void Start()
		{
			_reward = Instantiate(_rewardPrefab, _startObject.transform);
			_reward.SetActive(false);
		}

		public void Move()
		{
			_reward.SetActive(true);
			var tween = _reward.transform.DOMove(_endObject.transform.position, _duration);
			tween.onComplete = MoveBack;
		}

		private void MoveBack()
		{
			_reward.SetActive(false);
			_reward.transform.position = _startObject.transform.position;
		}
	}
}