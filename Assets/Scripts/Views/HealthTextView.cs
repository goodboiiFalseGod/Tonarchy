using UnityEngine;
using DG.Tweening;
using TMPro;

public class HealthTextView : MonoBehaviour
{
    [SerializeField] private MeshRenderer _healthRenderer;
    [SerializeField] private TextMeshPro _tmpText;
    private Sequence _sequence;

    private void Start()
    {
        _healthRenderer.enabled = false;
    }

    public void ShowHealth(float playTime, float current, float max)
    {
        _tmpText.text = current + "/" + max;

        _sequence.Kill();

        _healthRenderer.enabled = true;

        _sequence = DOTween.Sequence();
        _sequence.AppendInterval(playTime);
        _sequence.OnComplete(() => _healthRenderer.enabled = false);
        _sequence.Play();
    }
}
