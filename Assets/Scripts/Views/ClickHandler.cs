using UnityEngine;
using Lean.Touch;
using System;
using Zenject;

namespace Tonarchy.MiniGame.Views
{
    public class ClickHandler : MonoBehaviour
    {
        public event Action<LeanFinger> Tapped;

        [Inject]
        private ProgressBar _progressBar;
        
        private bool _fingerDown;
        private bool _held;

        private LeanFinger _lastFinger;

        private void Start()
        {
            LeanTouch.OnFingerTap += _ => OnHexagonClick(_);
            LeanTouch.OnFingerTap += OnTap;
            LeanTouch.OnFingerDown += x =>
            {
                _fingerDown = true;
                _lastFinger = x;
            };
            LeanTouch.OnFingerUp += _ =>
            {
                _held = false;
                _fingerDown = false;
            };
        }

        private void Update()
        {
            if (!_fingerDown)
            {
                if (_held)
                {
                    if (OnHoldOvered(_lastFinger))
                    {
                        _progressBar.gameObject.SetActive(false);
                    }
                    
                    _held = false;
                }
                
                return;
            }

            if (_lastFinger.Age >= 0.5f && !_held)
            {
                if (OnHoldStarted(_lastFinger))
                {
                    _progressBar.gameObject.SetActive(true);
                    _progressBar.SetValue(_lastFinger.Age, 3f);
                    _progressBar.SetPosition(_lastFinger.ScreenPosition);
                }
            }
            
            if (_lastFinger.Age >= 3f && !_held)
            {
                if (OnHexagonHold(_lastFinger))
                {
                    _progressBar.gameObject.SetActive(false);
                }
                
                _held = true;
            }
        }

        private void OnTap(LeanFinger lean)
        {
            Tapped?.Invoke(lean);
        }

        private static bool OnHexagonClick(LeanFinger finger)
        {
            if (finger.IsOverGui)
            {
                return false;
            }

            Ray ray = finger.GetRay();

            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != true) return false;
            IClickable clickable = hit.collider.gameObject.GetComponent<IClickable>();
            clickable?.OnClick(finger);
            return true;
        }

        private static bool OnHoldStarted(LeanFinger finger)
        {
            if (finger.IsOverGui)
            {
                return false;
            }

            Ray ray = finger.GetRay();

            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != true) return false;
            IHoldable clickable = hit.collider.gameObject.GetComponent<IHoldable>();
            clickable?.OnHoldStarted(finger);
            return true;
        }
        
        private static bool OnHoldOvered(LeanFinger finger)
        {
            if (finger.IsOverGui)
            {
                return false;
            }

            Ray ray = finger.GetRay();

            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != true) return false;
            IHoldable clickable = hit.collider.gameObject.GetComponent<IHoldable>();
            clickable?.OnHoldOvered(finger);
            return true;
        }
        
        private static bool OnHexagonHold(LeanFinger finger)
        {
            if (finger.IsOverGui)
            {
                return false;
            }

            Ray ray = finger.GetRay();

            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != true) return false;
            IHoldable clickable = hit.collider.gameObject.GetComponent<IHoldable>();
            clickable?.OnHold(finger);
            return true;
        }
    }
}
