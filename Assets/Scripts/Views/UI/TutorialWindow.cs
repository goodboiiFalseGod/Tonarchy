using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
	public class TutorialWindow : MonoBehaviour
	{
		[SerializeField] private GameObject _panel;
		[SerializeField] private Button _closeButton;
		
		public GameObject Panel => _panel;
		public Button CloseButton => _closeButton;

		public void Toggle(bool isActive)
		{
			_panel.SetActive(isActive);
		}
	}
}