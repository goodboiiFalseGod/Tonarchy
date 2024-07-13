using TMPro;
using UnityEngine;

namespace Tonarchy.MiniGame.UI
{
	public class IncomeCounter : MonoBehaviour
	{
		[SerializeField] private TMP_Text _counter;

		public void SetCount(int count)
		{
			_counter.text = $"{count} AO";
		}
	}
}