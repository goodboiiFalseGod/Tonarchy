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
        var hit = default(RaycastHit);

        var hit2 = Physics2D.Raycast(ray.origin, ray.direction);

        if (hit2.collider == true)
        {
            var tmp = hit2.collider.gameObject.GetComponent<IClickable>();

            if (tmp != null)
            {
                tmp.OnClick();
            }
        }
    }
}
