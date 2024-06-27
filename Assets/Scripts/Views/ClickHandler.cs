using UnityEngine;
using UnityEngine.EventSystems;
using Lean.Touch;

public class ClickHandler : MonoBehaviour
{
    void Start()
    {
        LeanTouch.OnFingerTap += OnFingerTap;
    }

    public void OnFingerTap(LeanFinger lean)
    {
        var ray = lean.GetRay();

        var hit = Physics2D.Raycast(ray.origin, ray.direction);

        if (hit.collider == true)
        {
            var tmp = hit.collider.gameObject.GetComponent<IClickable>();

            if (tmp != null)
            {
                tmp.OnClick();
            }
        }
    }
}
