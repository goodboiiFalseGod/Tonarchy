using System;
using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
	public class HexagonView : MonoBehaviour, IClickable
	{
		public event Action OnClick;

		[SerializeField] private GameObject _background;
		[SerializeField] private LightningView _lightningView;
		[SerializeField] private FogView _fogView;
		[SerializeField] private HealthTextView _healthextView;

		private SpriteRenderer _bgSpriteRenderer;

		public LightningView LightningView => _lightningView;
		public FogView FogView => _fogView;
		public HealthTextView HealthextView => _healthextView;

		private void Start()
		{
			_bgSpriteRenderer = _background.GetComponent<SpriteRenderer>();
		}

        void IClickable.OnClick()
        {
			OnClick?.Invoke();
        }

        public void SetBackground(Sprite newBackgroundSprite)
		{
			var bgSpriteRenderer = _background.GetComponent<SpriteRenderer>();
			bgSpriteRenderer.sprite = newBackgroundSprite;
		}
    }
}