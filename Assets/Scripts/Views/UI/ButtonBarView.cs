using TMPro;
using UnityEngine;
using System;
using DG.Tweening;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class ButtonBarView : MonoBehaviour
    {
        public event Action OnLevelUp;
        public event Action OnWithdraw;
        
        [SerializeField] private Button _levelUpButton;
        [SerializeField] private Button _withdrawButton;

        private float _currentTransparency = 1;

        private void Start()
        {
            Debug.Log(_levelUpButton);
            _levelUpButton.onClick.AddListener(HandleLevelUpClick);
            _withdrawButton.onClick.AddListener(HandleWithdrawClick);
        }

        private void HandleLevelUpClick()
        {
            OnLevelUp?.Invoke();
        }
        
        private void HandleWithdrawClick()
        {
            OnWithdraw?.Invoke();
        }

        public void ToggleLevelUpButton(bool isActive)
        {
            _levelUpButton.gameObject.SetActive(isActive);
        }
    }
}