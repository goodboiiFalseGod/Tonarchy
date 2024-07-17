using DG.Tweening;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

namespace Tonarchy.MiniGame.Views
{
	public class StatueView : MonoBehaviour
	{
		private const float StartOpacity = 100;
		private const float FinishOpacity = 0;
		private const float TimeToBlink = 0.2f;
		private const float TopOffset = 2f;
		private const float BottomOffset = 1f;
		private const float SideOffset = 0.7f;
		private const float TimeFadeIndicator = 1f;
		private const float MoveDistance = 0.3f;
		
		[SerializeField] private SpriteRenderer _visor;
		[SerializeField] private SpriteRenderer _aoSign;
		[SerializeField] private GameObject _indicatorPrefab;

		private ObjectPool<SpriteRenderer> _indicatorsPool;

		private void Awake()
		{
			_indicatorsPool = new ObjectPool<SpriteRenderer>(
				createFunc: CreateIndicator,
				actionOnGet: SetupIndicator,
				actionOnDestroy: DestroyIndicator,
				defaultCapacity: 20
				);
		}

		public void ShowIncomeEffect()
		{
			ShowAverage();
			Blink();
		}
		
		private void ShowAverage()
		{
			var indicatorSprite = _indicatorsPool.Get();
			var indicator = indicatorSprite.gameObject;
			var postition = MakeRandomPosition();
			indicator.transform.position = postition;

			var sequence = DOTween.Sequence();
			var fadeIn = indicatorSprite.DOFade(FinishOpacity, TimeFadeIndicator);
			var moveUp = indicator.transform.DOMoveY(postition.y + MoveDistance, TimeFadeIndicator);
			sequence.Append(fadeIn);
			sequence.Join(moveUp);
			sequence.OnComplete(() => _indicatorsPool?.Release(indicatorSprite));
		}

		private Vector3 MakeRandomPosition()
		{
			var parentPos = gameObject.transform.position;
			var y = Random.Range(BottomOffset, TopOffset) + parentPos.y;
			var x = Random.Range(-SideOffset, SideOffset) + parentPos.x;
			
			return new Vector3(x, y, 0);
		}

		private SpriteRenderer CreateIndicator()
		{
			var indicator = Instantiate(_indicatorPrefab, gameObject.transform);
			var spriteRenderer = indicator.GetComponent<SpriteRenderer>();
			return spriteRenderer;
		}

		private void SetupIndicator(SpriteRenderer indicatorSprite)
		{
			indicatorSprite.color = Color.white;
		}

		private void DestroyIndicator(SpriteRenderer indicatorSprite)
		{
			Destroy(indicatorSprite.gameObject);
		}

		private void Blink()
		{
			var halfTime = TimeToBlink / 2;
			var sequence = DOTween.Sequence();
			
			var fadeOutVisor = _visor.DOFade(StartOpacity, halfTime);
			var fadeInVisor = _visor.DOFade(FinishOpacity, halfTime);
			var fadeOutAoSign = _aoSign.DOFade(StartOpacity, halfTime);
			var fadeInAoSign = _aoSign.DOFade(FinishOpacity, halfTime);
			sequence.Append(fadeOutVisor);
			sequence.Join(fadeOutAoSign);
			sequence.Append(fadeInVisor);
			sequence.Join(fadeInAoSign);
			sequence.SetEase(Ease.Linear);
		}
	}
}