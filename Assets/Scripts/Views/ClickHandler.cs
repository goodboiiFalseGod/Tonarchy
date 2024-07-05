using UnityEngine;
using Lean.Touch;
using System;
using System.Linq;

namespace Tonarchy.MiniGame.Views
{
    public class ClickHandler : MonoBehaviour
    {
        public event Action<LeanFinger> Tapped;

        private bool _fingerDown;
        private float _holdTime = 0f;

        private LeanFinger _lastFinger;

        private void Start()
        {
            LeanTouch.OnFingerTap += OnHexagonClick;
            LeanTouch.OnFingerTap += OnTap;
            LeanTouch.OnFingerDown += x =>
            {
                _fingerDown = true;
                _lastFinger = x;
            };
            LeanTouch.OnFingerUp += _ => _fingerDown = false;
        }

        private void Update()
        {
            if (!_fingerDown)
            {
                _holdTime = 0f;
                return;
            }
            
            _holdTime += Time.deltaTime;

            if (_lastFinger.Age >= 1f)
            {
                OnHexagonHold(_lastFinger);
            }
        }

        private void OnTap(LeanFinger lean)
        {
            Tapped?.Invoke(lean);
        }

        private static void OnHexagonClick(LeanFinger finger)
        {
            if (finger.IsOverGui)
            {
                return;
            }

            Ray ray = finger.GetRay();

            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != true) return;
            IClickable clickable = hit.collider.gameObject.GetComponent<IClickable>();
            clickable?.OnClick();
        }

        private static void OnHexagonHold(LeanFinger finger)
        {
            if (finger.IsOverGui)
            {
                return;
            }

            Ray ray = finger.GetRay();

            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != true) return;
            IHoldable clickable = hit.collider.gameObject.GetComponent<IHoldable>();
            clickable?.OnHold();
        }
    }
}
