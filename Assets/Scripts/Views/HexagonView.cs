using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Drawing;
using Lean.Touch;
using TMPro;
using Tonarchy.MiniGame.Constants;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace Tonarchy.MiniGame.Views
{
	public class HexagonView : MonoBehaviour, IClickable, IHoldable
	{
		public event Action<LeanFinger> Clicked;
		public event Action<LeanFinger> Held;
		public event Action<LeanFinger> HoldStarted;
		public event Action<LeanFinger> HoldOvered; 

		[SerializeField] private GameObject _background;
		[SerializeField] private LightningView _lightningView;
		[SerializeField] private FogView _fogView;
		[SerializeField] private HealthTextView _fogTextView;
		[SerializeField] private SpriteRenderer _selection;
		[FormerlySerializedAs("_populationCountView")] [SerializeField] private AoIncomeView _aoIncomeView;
		[SerializeField] private GameObject _heroView;
		[SerializeField] private GameObject _spawnDirectory;
		[SerializeField] private AoCurrencyHexView _currencyView;
		[SerializeField] private StatueView _statueView;
		[SerializeField] private GameObject[] _buildingsSpawnPoints;
		[SerializeField] private GameObject[] _envSpawnPoints;
		[SerializeField] private TextMeshPro _incomeText;

		private SpriteRenderer _bgSpriteRenderer;

		public LightningView LightningView => _lightningView;
		public FogView FogView => _fogView;
		public HealthTextView HealthTextView => _fogTextView;
		public GameObject[] BuildingsSpawnPoints => _buildingsSpawnPoints;
		public GameObject[] EnvSpawnPoints => _envSpawnPoints;
		public AoIncomeView AOIncomeView => _aoIncomeView;
		public AoCurrencyHexView CurrencyView => _currencyView;
		public StatueView StatueView => _statueView;

		public bool HoldAvailable = false;

		private void Awake()
		{
			_bgSpriteRenderer = _background.GetComponent<SpriteRenderer>();
		}

        public void OnClick(LeanFinger leanFinger)
        {
			Clicked?.Invoke(leanFinger);
        }

        public void OnHoldStarted(LeanFinger leanFinger)
        {
	        HoldStarted?.Invoke(leanFinger);
        }

        public void OnHold(LeanFinger leanFinger)
        {
	        Held?.Invoke(leanFinger);
        }

        public void OnHoldOvered(LeanFinger leanFinger)
        {
	        HoldOvered?.Invoke(leanFinger);
        }

        public bool Available()
        {
	        return HoldAvailable;
        }

        public void SetBackground(Sprite newBackgroundSprite)
        {
	        _bgSpriteRenderer.gameObject.transform.position += 0.04f * Vector3.up * newBackgroundSprite.pivot.y;
	        _bgSpriteRenderer.gameObject.transform.position += 0.04f * Vector3.forward * -newBackgroundSprite.pivot.y;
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

		private MapConfig _mapConfig;
		
		
		public void DrawIncomeOneFrame(Vector2Int position, Dictionary<Vector2Int, float> incomeSources, MapConfig mapConfig)
		{
			_mapConfig = mapConfig;
			
			foreach (var entry in incomeSources)
			{
				using (Draw.ingame.xy.WithLineWidth(5))
				{
					Color color = Color.red;

					if (entry.Value > 0f)
					{
						color = Color.green;
					}
					
					Draw.ingame.xy.Line(LogicalToReal(position), LogicalToReal(entry.Key), color);
				}
			}
		}

		public void DrawIncome(float value)
		{
			if (value == 0)
			{
				_incomeText.gameObject.SetActive(false);
				return;
			}
			else
			{
				_incomeText.gameObject.SetActive(true);
			}
			
			Color color = Color.red;

			if (value > 0f)
			{
				color = Color.green;
			}
			
			_incomeText.color = color;
			_incomeText.text = value.ToString();
		}

		public Vector2 LogicalToReal(Vector2Int logicalCoord)
		{
			Vector2 result = new Vector2(logicalCoord.x * _mapConfig.OffsetX, logicalCoord.y * _mapConfig.OffsetY);

			result += new Vector2(0, _mapConfig.OffsetY * 1.5f);

			return result;
		}

		public void DestroySelf()
		{
			ClearOnClick();
			Destroy(gameObject);
		}
	}
}