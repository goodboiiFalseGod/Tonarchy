using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
	public class MapView : MonoBehaviour
	{
		public HexagonView FlatLandHex => _flatLandHex;
		public GameObject Map => _map;
		
		[SerializeField] private HexagonView _flatLandHex;
		[SerializeField] private GameObject _statueHex;
		[SerializeField] private GameObject _map;

		public HexagonView InstantiateHexagon(Vector2 position)
		{
			return Instantiate(_flatLandHex, position, Quaternion.identity, _map.transform);
		}
		
		public GameObject InstantiateStatue(Vector2 position)
		{
			return Instantiate(_statueHex, position, Quaternion.identity, _map.transform);
		}

		public void DestroyHexagon(HexagonView hexagonView)
		{
			if (hexagonView!= null)
			{
				Destroy(hexagonView.gameObject);
			}
		}
	}
}