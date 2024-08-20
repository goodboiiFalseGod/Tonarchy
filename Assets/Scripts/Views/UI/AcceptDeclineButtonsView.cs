using System;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI                                                                                               
{
    public class AcceptDeclineButtonsView : MonoBehaviour
    {
        [SerializeField] private Button _acceptButton;
        [SerializeField] private Button _declineButton;

        public event Action AcceptClicked;
        public event Action DeclineClicked;

        private void Awake()
        {
            _acceptButton.onClick.AddListener(() => AcceptClicked?.Invoke());
            _declineButton.onClick.AddListener(() => DeclineClicked?.Invoke());
        }

        public void Toggle(bool state)
        {
            gameObject.SetActive(state);
        }
    }
}