using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
	public class MapView : MonoBehaviour
	{
		public GameObject FlatLandHex => _flatLandHex;
		public GameObject Map => _map;
		
		[SerializeField] private GameObject _flatLandHex;
		[SerializeField] private GameObject _statueHex;
		[SerializeField] private GameObject _map;

		public GameObject InstantiateHexagon(Vector2 position)
		{
			return Instantiate(_flatLandHex, position, Quaternion.identity, _map.transform);
		}
		
		public GameObject InstantiateStatue(Vector2 position)
		{
			return Instantiate(_statueHex, position, Quaternion.identity, _map.transform);
		}
	}
}