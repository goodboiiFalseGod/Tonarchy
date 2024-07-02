using UnityEngine;
using DG.Tweening;

namespace Tonarchy.MiniGame.Views
{
    public class LightningView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _lightningRenderer;
        private Sequence _sequence;

        private void Start()
        {
            _lightningRenderer.enabled = false;
        }

        public void PlayLightning(float playTime)
        {
            _sequence.Kill();

            _lightningRenderer.enabled = true;

            _sequence = DOTween.Sequence();
            _sequence.AppendInterval(playTime);
            _sequence.OnComplete(() => _lightningRenderer.enabled = false);
            _sequence.Play();
        }
    }
}
