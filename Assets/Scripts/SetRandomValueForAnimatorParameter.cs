using UnityEngine;

public class SetRandomValueForAnimatorParameter : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private string _parameterName;
    [SerializeField] private float _minValue, _maxValue;

    private void Awake() => _animator.SetFloat(_parameterName, Random.Range(_minValue, _maxValue));
}
