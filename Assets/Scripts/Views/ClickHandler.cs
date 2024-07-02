using UnityEngine;
using Lean.Touch;

namespace Tonarchy.MiniGame.Views
{
    public class ClickHandler : MonoBehaviour
    {
        private void Start()
        {
            LeanTouch.OnFingerTap += OnFingerTap;
        }

        private void OnFingerTap(LeanFinger lean)
        {
            if (lean.IsOverGui)
            {
                return;
            }

            Ray ray = lean.GetRay();

            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != true) return;
            IClickable clickable = hit.collider.gameObject.GetComponent<IClickable>();
            clickable?.OnClick();
        }
    }
}
