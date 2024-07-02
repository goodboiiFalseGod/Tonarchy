using UnityEngine;
using Lean.Touch;
using System;

namespace Tonarchy.MiniGame.Views
{
    public class ClickHandler : MonoBehaviour
    {
        public event Action<LeanFinger> Tapped;

        private void Start()
        {
            LeanTouch.OnFingerTap += OnHexagonClick;
            LeanTouch.OnFingerTap += OnTap;
        }

        private void OnTap(LeanFinger lean)
        {
            Tapped?.Invoke(lean);
        }

        private void OnHexagonClick(LeanFinger lean)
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
