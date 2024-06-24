using System;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Tonarchy.MiniGame.Systems;
using UnityEngine;
using Zenject;

namespace Tonarchy.MiniGame.Core.ECS
{
	public class EcsStartup : IInitializable, ITickable, IDisposable
	{
		private readonly MapInitializationSystem _mapInitializationSystem;
		private EcsWorld _world;
		private EcsSystems _systems;

		public EcsStartup(MapInitializationSystem mapInitializationSystem)
		{
			_mapInitializationSystem = mapInitializationSystem;
			Debug.Log(_mapInitializationSystem);
		}

		public void Initialize()
		{
			_world = new EcsWorld();
			_systems = new EcsSystems(_world);

			_systems
				.Add(_mapInitializationSystem)
#if UNITY_EDITOR
				.Add(new Leopotam.EcsLite.UnityEditor.EcsWorldDebugSystem())
#endif
				.Inject()
				.Init();
		}

		public void Tick()
		{
			_systems.Run();
		}

		public void Dispose()
		{
			if (_systems != null) {
				_systems.Destroy ();
				_systems = null;
				_world.Destroy ();
				_world = null;
			}
		}
	}
}