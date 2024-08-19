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
        private bool _heldStarted;
        private bool _heldLegal = true;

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
            if (!_fingerDown || LeanTouch.Fingers.Count > 1)
            {
                if (_held || _heldStarted)
                {
                    OnHoldOvered(_lastFinger);
                    _progressBar.gameObject.SetActive(false);
                    
                    _held = false;
                    _heldStarted = false;
                    _heldLegal = true;
                }
                
                return;
            }

            if (!_heldLegal)
            {
                return;
            }

            if (_heldLegal && _heldStarted)
            {
                if (!IsOverHex(_lastFinger))
                {
                    _heldLegal = false;
                    _progressBar.gameObject.SetActive(false);
                    return;
                }

                _progressBar.SetValue(_lastFinger.Age, 3f);
                _progressBar.SetPosition(_lastFinger.ScreenPosition);
            }
            
            if (_lastFinger.Age >= 0.1f && !_heldStarted)
            {
                string name;
                
                if (OnHoldStarted(_lastFinger, out name))
                {
                    _progressBar.gameObject.SetActive(true);
                    _progressBar.SetValue(_lastFinger.Age, 3f);
                    _progressBar.SetPosition(_lastFinger.ScreenPosition);
                    _progressBar.SetHexagonName(name);

                    _heldLegal = true;
                }
                else
                {
                    _heldLegal = false;
                }

                _heldStarted = true;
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

        private static bool IsOverHex(LeanFinger finger)
        {
            if (finger.IsOverGui)
            {
                return false;
            }

            Ray ray = finger.GetRay();

            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != true) return false;
            IHoldable holdable = hit.collider.gameObject.GetComponent<IHoldable>();
            return holdable.Available();
        }

        private static bool OnHexagonClick(LeanFinger finger)
        {
            if (finger.IsOverGui)
            {
                return false;
            }

            Ray ray = finger.GetRay();

            // Получаем все объекты, пересеченные лучом
            RaycastHit2D[] hits = Physics2D.RaycastAll(ray.origin, ray.direction);

            if (hits.Length == 0) return false;

            bool clicked = false;

            foreach (var hit in hits)
            {
                IClickable clickable = hit.collider.gameObject.GetComponent<IClickable>();
                if (clickable != null)
                {
                    clickable.OnClick(finger);
                    clicked = true;
                }
            }

            return clicked;
        }

        private static bool OnHoldStarted(LeanFinger finger, out string name)
        {
            name = string.Empty;
            
            if (finger.IsOverGui)
            {
                return false;
            }

            Ray ray = finger.GetRay();

            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

            if (hit.collider != true) return false;
            IHoldable clickable = hit.collider.gameObject.GetComponent<IHoldable>();
            clickable?.OnHoldStarted(finger);
            name = clickable.GetName();
            return clickable.Available();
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
            return clickable.Available();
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
            return clickable.Available();
        }
    }
}
