using UnityEngine;
using UnityEngine.UI;

namespace Tonarchy.MiniGame.UI
{
	public class ClaimNewPackView : MonoBehaviour
	{
		public ClaimHexScrollbar HexScrollbar => _claimHexScrollbar;
		public Button ClaimButton  => _claimButton;
		
		[SerializeField] private ClaimHexScrollbar _claimHexScrollbar;
		[SerializeField] private Button _claimButton;
	}
}