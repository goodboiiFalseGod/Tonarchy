using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Tonarchy.MiniGame.Views
{
	public class FogBorderView : MonoBehaviour
	{
		[SerializeField] private GameObject _fogPrefab;
		private ObjectPool<GameObject> _indicatorsPool;
		private List<GameObject> _activeFog = new();

		private void Awake()
		{
			_indicatorsPool = new ObjectPool<GameObject>(
				createFunc: CreateFog,
				actionOnGet: SetUpFog,
				actionOnRelease: ReleaseFog,
				actionOnDestroy: DestroyFog,
				defaultCapacity: 20
			);
		}

		public void CreateFog(List<Vector2> positions)
		{
			foreach (var position in positions)
			{
				var fogObject = _indicatorsPool.Get();
				_activeFog.Add(fogObject);
				fogObject.transform.position = position;
			}
		}

		public void ClearFog()
		{
			foreach (var fogObject in _activeFog)
			{
				_indicatorsPool.Release(fogObject);	
			}
			_activeFog.Clear();
		}

		private GameObject CreateFog()
		{
			return Instantiate(_fogPrefab, gameObject.transform);
		}

		private void SetUpFog(GameObject fogObject)
		{
			fogObject.SetActive(true);
		}

		private void ReleaseFog(GameObject fogObject)
		{
			fogObject.SetActive(false);
		}

		private void DestroyFog(GameObject fogObject)
		{
			Destroy(fogObject.gameObject);
		}
	}
}