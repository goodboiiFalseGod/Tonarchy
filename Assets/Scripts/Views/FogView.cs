using UnityEngine;

public class FogView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _fogRenderer;
   
    public void SetTransparency(float transparencyPercantage)
    {
        Color tmp = _fogRenderer.color;
        tmp.a = tmp.a * transparencyPercantage * 0.01f;
        _fogRenderer.color = tmp;
    }
}
