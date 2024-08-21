using System;
using System.Collections.Generic;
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

		[SerializeField] private SpriteRenderer _bgSpriteRenderer;
		[SerializeField] private SpriteRenderer _bgDecorationSpriteRenderer;
		[SerializeField] private SpriteRenderer _frontDecorationSpriteRenderer1;
		[SerializeField] private SpriteRenderer _frontDecorationSpriteRenderer2;
		[SerializeField] private SelectionView _selectionView;
		[SerializeField] private AoIncomeView _aoIncomeView;
		[SerializeField] private AoCurrencyHexView _currencyView;
		[SerializeField] private TextMeshPro _aoIncomeText;
		[SerializeField] private TextMeshPro _fyreIncomeText;
		[SerializeField] private GameObject _collect;
		[SerializeField] private LightningView _lightningView;
		
		public AoIncomeView AOIncomeView => _aoIncomeView;
		public AoCurrencyHexView CurrencyView => _currencyView;

		public GameObject Collect => _collect;

		public bool HoldAvailable = false;

		private string _name;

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

        public string GetName()
        {
	        return _name;
        }

        public void Initialize(Sprite newBackgroundSprite, string name)
        {
			_bgSpriteRenderer.sprite = newBackgroundSprite;
			_name = name;
        }

        public void SetBackgroundDecoration(Sprite newBackgroundDecorationSprite)
        {
	        _bgDecorationSpriteRenderer.sprite = newBackgroundDecorationSprite;

	        if (Random.value > 0.5f)
	        {
		        float xOffset = _bgDecorationSpriteRenderer.sprite.pivot.x - 50f;
		        _bgDecorationSpriteRenderer.gameObject.transform.position = new Vector3(
			        _bgDecorationSpriteRenderer.gameObject.transform.position.x - xOffset * 0.001f,
			        _bgDecorationSpriteRenderer.gameObject.transform.position.y,
			        _bgDecorationSpriteRenderer.gameObject.transform.position.z);
		        _bgDecorationSpriteRenderer.flipX = true;
	        }
        }
        public void SetForegroundDecoration1(Sprite newBackgroundDecorationSprite)
        {
	        _frontDecorationSpriteRenderer1.sprite = newBackgroundDecorationSprite;

	        if (Random.value > 0.5f)
	        {
		        float xOffset = _frontDecorationSpriteRenderer1.sprite.pivot.x - 50f;
		        _frontDecorationSpriteRenderer1.gameObject.transform.position = new Vector3(
			        _frontDecorationSpriteRenderer1.gameObject.transform.position.x - xOffset * 0.001f,
			        _frontDecorationSpriteRenderer1.gameObject.transform.position.y,
			        _frontDecorationSpriteRenderer1.gameObject.transform.position.z);
		        _frontDecorationSpriteRenderer1.flipX = true;
	        }
        }
        public void SetForegroundDecoration2(Sprite newBackgroundDecorationSprite)
        {
	        _frontDecorationSpriteRenderer2.sprite = newBackgroundDecorationSprite;

	        if (Random.value > 0.5f)
	        {
		        float xOffset = _frontDecorationSpriteRenderer2.sprite.pivot.x - 50f;
		        _frontDecorationSpriteRenderer2.gameObject.transform.position = new Vector3(
			        _frontDecorationSpriteRenderer2.gameObject.transform.position.x - xOffset * 0.001f,
			        _frontDecorationSpriteRenderer2.gameObject.transform.position.y,
			        _frontDecorationSpriteRenderer2.gameObject.transform.position.z);
		        _frontDecorationSpriteRenderer2.flipX = true;
	        }
        }

		public void SetSelection(SelectionView.SelectionType selectionType)
		{
			_selectionView.SetSelection(selectionType);
		}

		public void SetTransparency(float value)
		{
			_bgSpriteRenderer.color = new Color(_bgSpriteRenderer.color.r, _bgSpriteRenderer.color.g,
				_bgSpriteRenderer.color.b, value);
		}

		public void SetLayer(int layer)
		{
			_bgSpriteRenderer.sortingOrder = layer;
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
					
					using (Draw.ingame.xy.WithLineWidth(1.5f)) {
						Draw.ingame.xy.Arrowhead( Vector2.Lerp(LogicalToReal(position), LogicalToReal(entry.Key), 0.65f)  , LogicalToReal(entry.Key) - LogicalToReal(position), 0.25f, color);
					}
					
				}
			}
		}

		public void DrawIncome(float value, bool fyre)
		{ 
			if (value == 0)
			{
				_aoIncomeText.gameObject.SetActive(false);
				return;
			}
			else
			{
				_aoIncomeText.gameObject.SetActive(true);
			}
			
			Color color = Color.red;

			if (value > 0f)
			{
				color = Color.green;
			}
			
			_aoIncomeText.color = color;

			_aoIncomeText.text = "+" + value.ToString() ;
			
			if (fyre)
			{
				_aoIncomeText.text += "<sprite=\"EmojiOne\" name=\"Fire\"> ";
			}
			else
			{
				_aoIncomeText.text += "<sprite=\"EmojiOne\" name=\"AO\"> ";
			}
		}

		public Vector2 LogicalToReal(Vector2Int logicalCoord)
		{
			Vector2 result = new Vector2(logicalCoord.x * _mapConfig.OffsetX, logicalCoord.y * _mapConfig.OffsetY);

			result += new Vector2(0, _mapConfig.OffsetY * 1.5f);

			return result;
		}

		public void ToggleCollect(bool state)
		{
			_collect.gameObject.SetActive(state);
		}

		public void DisplayLightning()
		{
			_lightningView.PlayLightning(0.2f);
		}

		public void DestroySelf()
		{
			ClearOnClick();
			Destroy(gameObject);
		}
	}
}