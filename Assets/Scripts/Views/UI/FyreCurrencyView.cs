using DG.Tweening;
using TMPro;
using Tonarchy.MiniGame.Views;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class FyreCurrencyView : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI _text;
        // TODO Remove after fix bug with TextMeshPro on iOS
        [SerializeField]
        private Text _text1;

        public void SetCurrency(float value)
        {
            _text.text = SetFire(value.ToString());
            // TODO Remove after fix bug with TextMeshPro on iOS
            _text1.text = value.ToString();
        }
        
        public void SetCurrency(float value, HexagonView hexagonView)
        {
            Vector3 startPosition = hexagonView.Collect.transform.position;
            Vector3 endPosition = Camera.main.ScreenToWorldPoint(transform.position);
            
            Sequence seq = DOTween.Sequence();
            seq.Append(hexagonView.Collect.transform.DOScale(0f, 0.3f));
            seq.Join(hexagonView.Collect.transform.DOMove(endPosition, 0.3f));

            seq.OnComplete(() =>
            {
                hexagonView.Collect.transform.DOScale(1f, 0);
                hexagonView.Collect.transform.DOMove(startPosition, 0f);
                hexagonView.ToggleCollect(false);
            });
            
            _text.text = SetFire(value.ToString());
            // TODO Remove after fix bug with TextMeshPro on iOS
            _text1.text = value.ToString();
        }

        private string SetFire(string count)
        {
            return "<sprite=\"EmojiOne\" name=\"Fire\"> " + count;
        }
    }
}