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
		[SerializeField] private HealthTextView _fogTextView;
		[SerializeField] private SpriteRenderer _selection;
		[SerializeField] private PopulationCountView _populationCountView;
		[SerializeField] private GameObject[] _buildingsSpawnPoints;
		[SerializeField] private GameObject[] _envSpawnPoints;

		private SpriteRenderer _bgSpriteRenderer;

		public LightningView LightningView => _lightningView;
		public FogView FogView => _fogView;
		public HealthTextView HealthTextView => _fogTextView;
		public PopulationCountView PopulationCountView => _populationCountView;
		public GameObject[] BuildingsSpawnPoints => _buildingsSpawnPoints;
		public GameObject[] EnvSpawnPoints => _envSpawnPoints;

		private void Awake()
		{
			_bgSpriteRenderer = _background.GetComponent<SpriteRenderer>();
		}

        void IClickable.OnClick()
        {
			OnClick?.Invoke();
        }

        public void SetBackground(Sprite newBackgroundSprite)
		{
			_bgSpriteRenderer.sprite = newBackgroundSprite;
		}

		public void SetSelection(bool enabled)
		{
			_selection.gameObject.SetActive(enabled);
		}
    }
}