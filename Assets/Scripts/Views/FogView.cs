using UnityEngine;

public class FogView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _fogRenderer;
   
    public void SetTransparency(float transparency)
    {
        Color color = _fogRenderer.color;

        if (transparency == 0)
            color.a = 0;
        else
            color.a = .5f + .5f * transparency;
        
        _fogRenderer.color = color;
    }

    public void Disable()
    {
        _fogRenderer.gameObject.SetActive(false);
    }
}
