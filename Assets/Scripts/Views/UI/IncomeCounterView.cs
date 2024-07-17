using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
	public class IncomeCounter : MonoBehaviour
	{
		[SerializeField] private TMP_Text _counter;
		// TODO Remove after fix bug with TextMeshPro on iOS
		[SerializeField] private Text _tempText;

		public void SetCount(int count)
		{
			_counter.text = $"{count}/m";
			// TODO Remove after fix bug with TextMeshPro on iOS
			_tempText.text = $"{count}/m";
		}
	}
}