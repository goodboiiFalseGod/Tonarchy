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
		private StatueView _statueView;

		public HexagonView InstantiateHexagon(Vector2 position)
		{
			return Instantiate(_flatLandHex, position, Quaternion.identity, _map.transform);
		}
		
		public GameObject InstantiateStatue(Vector2 position)
		{
			var statue = Instantiate(_statueHex, position, Quaternion.identity, _map.transform);
			_statueView = statue.GetComponentInChildren<StatueView>();
			return statue;
		}

		public void UpdateStatue(Sprite newStatue)
		{
			_statueView?.UpdateView(newStatue);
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