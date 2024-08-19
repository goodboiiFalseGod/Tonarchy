using DG.Tweening;
using TMPro;
using Tonarchy.MiniGame.Authoring.TestHexagon;
using Tonarchy.MiniGame.Constants;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Tonarchy.MiniGame.UI
{
    public class AOAdjencyView : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _text;

        [SerializeField] private Image _aoImage;
        // TODO Remove after fix bug with TextMeshPro on iOS
        [SerializeField]
        private Text _text1;

        [Inject] private readonly MapConfig _mapConfig;
        [Inject] private readonly HexagonScrollbar _hexagonScrollbar;

        public void AnimateIncome(Transform target)
        {
            Vector2 screenPos = Camera.main.WorldToScreenPoint(target.position + Vector3.up * _mapConfig.OffsetY);
            Vector3 endPosition = _text1.transform.position;

            _aoImage.transform.position = screenPos;
            _aoImage.gameObject.SetActive(true);
            
            Sequence seq = DOTween.Sequence();
            seq.AppendInterval(0.3f);
            seq.Append(_aoImage.transform.DOScale(0f, 0.4f));
            seq.Join(_aoImage.transform.DOMove(endPosition, 0.4f));

            seq.onComplete += () =>
            {
                _aoImage.transform.DOScale(1f, 0);
                _aoImage.gameObject.SetActive(false);
            };
        }
        
        public void AnimateDecrease(HexagonPrefab hexagonPrefab)
        {
            Vector2 screenPos = _hexagonScrollbar.Elements[hexagonPrefab].transform.position;
            Vector3 startPosition = _text1.transform.position;

            _aoImage.transform.position = startPosition;
            _aoImage.gameObject.SetActive(true);
            
            Sequence seq = DOTween.Sequence();
            seq.Append(_aoImage.transform.DOScale(0f, 0.4f));
            seq.Join(_aoImage.transform.DOMove(screenPos, 0.4f));

            seq.onComplete += () =>
            {
                _aoImage.transform.DOScale(1f, 0);
                _aoImage.gameObject.SetActive(false);
            };
        }
        
        public void SetCurrency(float value)
        {
            _text.text = value.ToString();
            // TODO Remove after fix bug with TextMeshPro on iOS
            _text1.text = value.ToString();
        }
    }
}