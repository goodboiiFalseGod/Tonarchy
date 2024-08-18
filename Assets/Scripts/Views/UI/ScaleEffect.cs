using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class ScaleEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Vector3 _minScale = new(0.8f,0.8f,0.8f);
    [SerializeField] private float _timeScale = 0.5f;

    private Vector3 _currentScale;

    private void Start()
    {
        _currentScale = transform.localScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.DOScale(_minScale, _timeScale);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.DOScale(_currentScale, _timeScale);
    }
}
