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
		[SerializeField] private GameObject _spawnDirectory;
		[SerializeField] private GameObject[] _buildingsSpawnPoints;
		[SerializeField] private GameObject[] _envSpawnPoints;
		[SerializeField] private AoCurrencyHexView _currencyView;

		private SpriteRenderer _bgSpriteRenderer;

		public LightningView LightningView => _lightningView;
		public FogView FogView => _fogView;
		public HealthTextView HealthTextView => _fogTextView;
		public GameObject[] BuildingsSpawnPoints => _buildingsSpawnPoints;
		public GameObject[] EnvSpawnPoints => _envSpawnPoints;
		public PopulationCountView PopulationCountView => _populationCountView;
		public AoCurrencyHexView CurrencyView => _currencyView;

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

		public void SpawnMapAsset(Vector3 position, Sprite asset, string name = "asset")
		{
			var mapAsset = new GameObject();
			mapAsset.transform.parent = _spawnDirectory.transform;
			mapAsset.transform.position = position;
			mapAsset.name = name;
			var spriteRenderer = mapAsset.AddComponent<SpriteRenderer>();
			spriteRenderer.sprite = asset;
			spriteRenderer.sortingOrder = 1;
		}
    }
}