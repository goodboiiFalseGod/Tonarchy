using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
	public class StatueView : MonoBehaviour
	{
		[SerializeField] private SpriteRenderer _statueView;

		public void UpdateView(Sprite newView)
		{
			_statueView.sprite = newView;
		}
	}
}