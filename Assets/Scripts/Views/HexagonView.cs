using System;
using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
	public class HexagonView : MonoBehaviour, IClickable, IHoldable
	{
		public event Action Clicked;
		public event Action Held;

		[SerializeField] private GameObject _background;
		[SerializeField] private LightningView _lightningView;
		[SerializeField] private FogView _fogView;
		[SerializeField] private HealthTextView _fogTextView;
		[SerializeField] private SpriteRenderer _selection;
		[SerializeField] private PopulationCountView _populationCountView;
		[SerializeField] private GameObject _heroView;

		private SpriteRenderer _bgSpriteRenderer;

		public LightningView LightningView => _lightningView;
		public FogView FogView => _fogView;
		public HealthTextView HealthTextView => _fogTextView;
		public PopulationCountView PopulationCountView => _populationCountView;

		private void Awake()
		{
			_bgSpriteRenderer = _background.GetComponent<SpriteRenderer>();
		}

        public void OnClick()
        {
			Clicked?.Invoke();
        }

        public void OnHold()
        {
	        Held?.Invoke();
        }

        public void SetBackground(Sprite newBackgroundSprite)
		{
			_bgSpriteRenderer.sprite = newBackgroundSprite;
		}

		public void SetSelection(bool enabled)
		{
			_selection.gameObject.SetActive(enabled);
		}
		
		public void ToggleHeroView(bool enabled)
		{
			_heroView.gameObject.SetActive(enabled);
		}
    }
}