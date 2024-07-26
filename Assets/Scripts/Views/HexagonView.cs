using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Lean.Touch;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Tonarchy.MiniGame.Views
{
	public class HexagonView : MonoBehaviour, IClickable, IHoldable
	{
		public event Action<LeanFinger> Clicked;
		public event Action<LeanFinger> Held;

		[SerializeField] private GameObject _background;
		[SerializeField] private LightningView _lightningView;
		[SerializeField] private FogView _fogView;
		[SerializeField] private HealthTextView _fogTextView;
		[SerializeField] private SpriteRenderer _selection;
		[SerializeField] private PopulationCountView _populationCountView;
		[SerializeField] private GameObject _heroView;
		[SerializeField] private GameObject _spawnDirectory;
		[SerializeField] private AoCurrencyHexView _currencyView;
		[SerializeField] private StatueView _statueView;
		[SerializeField] private GameObject[] _buildingsSpawnPoints;
		[SerializeField] private GameObject[] _envSpawnPoints;

		private SpriteRenderer _bgSpriteRenderer;

		public LightningView LightningView => _lightningView;
		public FogView FogView => _fogView;
		public HealthTextView HealthTextView => _fogTextView;
		public GameObject[] BuildingsSpawnPoints => _buildingsSpawnPoints;
		public GameObject[] EnvSpawnPoints => _envSpawnPoints;
		public PopulationCountView PopulationCountView => _populationCountView;
		public AoCurrencyHexView CurrencyView => _currencyView;
		public StatueView StatueView => _statueView;

		private void Awake()
		{
			_bgSpriteRenderer = _background.GetComponent<SpriteRenderer>();
		}

        public void OnClick(LeanFinger leanFinger)
        {
			Clicked?.Invoke(leanFinger);
        }

        public void OnHold(LeanFinger leanFinger)
        {
	        Held?.Invoke(leanFinger);
        }

        public void SetBackground(Sprite newBackgroundSprite)
		{
			_bgSpriteRenderer.sprite = newBackgroundSprite;
		}

		public void SetSelection(bool enabled)
		{
			_selection.gameObject.SetActive(enabled);
		}

		public void SetTransparency(float value)
		{
			_bgSpriteRenderer.color = new Color(_bgSpriteRenderer.color.r, _bgSpriteRenderer.color.g,
				_bgSpriteRenderer.color.b, value);
		}
		
		public void ToggleHeroView(bool enabled)
		{
			_heroView.gameObject.SetActive(enabled);
		}

		public void SetLayer(int layer)
		{
			_bgSpriteRenderer.sortingOrder = layer;
		}

		public IEnumerable<SpriteRenderer> PresetBuildings()
		{
			foreach (var spawnPoint in _buildingsSpawnPoints)
			{
				var position = spawnPoint.transform.position;
				var mapAsset = new GameObject();
				mapAsset.transform.parent = _spawnDirectory.transform;
				mapAsset.transform.position = position;
				mapAsset.name = "building_on_" + spawnPoint.name;
				var spriteRenderer = mapAsset.AddComponent<SpriteRenderer>();
				spriteRenderer.sortingOrder = 1;
				yield return spriteRenderer;
			}
		}

		public void ClearOnClick()
		{
			Clicked = null;
		}
	}
}