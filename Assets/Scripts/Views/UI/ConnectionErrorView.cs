using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
    public class ConnectionErrorView : MonoBehaviour
    {
        [SerializeField] private Button _retryButton;
        [SerializeField] private TMP_Text _descriptionTextbox;
        
        private UniTaskCompletionSource _retryButtonCompletionSource;

        private void Awake()
        {
            _retryButtonCompletionSource = new UniTaskCompletionSource();
            _retryButton.onClick.AddListener(() => _retryButtonCompletionSource.TrySetResult());
        }

        public async UniTask Show(string description)
        {
            gameObject.SetActive(true);
            _descriptionTextbox.text = description;
            await _retryButtonCompletionSource.Task;
            gameObject.SetActive(false);
        }
    }
}