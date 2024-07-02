using UnityEngine;
using DG.Tweening;
using TMPro;

namespace Tonarchy.MiniGame.Views
{
    public class HealthTextView : MonoBehaviour
    {
        [SerializeField] private MeshRenderer _fogRenderer;
        [SerializeField] private TextMeshPro _tmpText;
        private Sequence _sequence;

        private void Start()
        {
            _fogRenderer.enabled = false;
        }

        public void ShowHealth(float playTime, float current, float max)
        {
            _tmpText.text = current + "/" + max;

            _sequence.Kill();

            _fogRenderer.enabled = true;

            _sequence = DOTween.Sequence();
            _sequence.AppendInterval(playTime);
            _sequence.OnComplete(() => _fogRenderer.enabled = false);
            _sequence.Play();
        }
    }
}
