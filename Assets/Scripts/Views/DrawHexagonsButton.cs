using System;
using Leopotam.EcsLite;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.Views
{
    public class DrawHexagonsButton : MonoBehaviour
    {
        [SerializeField] private int _timeToEarn;
        [SerializeField] private int _recordToEarn;
        [SerializeField] private Button _button;
        [SerializeField] private Text _text;

        public int TimeToEarn => _timeToEarn;
        public int RecordToEarn => _recordToEarn;
        public event Action Clicked;

        private void Start()
        {
            _button.onClick.AddListener(() => Clicked?.Invoke());
        }
        
        public void SetAvailableDraw(int count)
        {
            _text.text = count.ToString();
        }
    }
}