using System;
using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
	public class HexagonView : MonoBehaviour
	{
		public event EventHandler OnClick;

		[SerializeField] private GameObject _background;
		private SpriteRenderer _bgSpriteRenderer;

		private void Start()
		{
			_bgSpriteRenderer = _background.GetComponent<SpriteRenderer>();
		}

		public void SetBackground(Sprite newBackgroundSprite)
		{
			var bgSpriteRenderer = _background.GetComponent<SpriteRenderer>();
			bgSpriteRenderer.sprite = newBackgroundSprite;
		}
	}
}