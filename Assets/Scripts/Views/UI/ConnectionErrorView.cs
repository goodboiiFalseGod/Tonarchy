using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class ConnectionErrorView : MonoBehaviour
    {
        [SerializeField] private Button _retryButton;
        [SerializeField] private TMP_Text _descriptionTextbox;

        private readonly Queue<CompletionSourceMessagePair> _queue = new();
        
        public async UniTask RequestRetry(string message)
        {
            UniTaskCompletionSource completionSource = new();
            CompletionSourceMessagePair completionSourceMessagePair = new() {CompletionSource = completionSource, Message = message};
            _queue.Enqueue(completionSourceMessagePair);
            Show();
            await completionSource.Task;
        }

        private void Awake() => _retryButton.onClick.AddListener(OnButtonClicked);

        private void OnButtonClicked()
        {
            Assert.IsTrue(_queue.Count > 0);
            
            CompletionSourceMessagePair pair = _queue.Dequeue();
            pair.CompletionSource.TrySetResult();

            if (_queue.Count < 1)
            {
                gameObject.SetActive(false);
                return;
            }

            SetDescription();
        }

        private void Show()
        {
            if (gameObject.activeSelf) return;
            Assert.IsTrue(_queue.Count > 0);
            gameObject.SetActive(true);
            SetDescription();
        }

        private void SetDescription()
        {
            _descriptionTextbox.text = _queue.Peek().Message;
        }

        private struct CompletionSourceMessagePair
        {
            public UniTaskCompletionSource CompletionSource;
            public string Message;
        }
    }
}