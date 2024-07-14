using System;
using System.Collections.Generic;
using Leopotam.EcsLite;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace Tonarchy.MiniGame.Core.ECS
{
	public class EcsInstaller : Installer<EcsInstaller>
	{
		public override void InstallBindings()
		{
			Container.Bind<PauseDetector>().FromFactory<PauseDetectorFactory>();
			Container.Bind<SystemFactory>().AsSingle();
			Container.Bind<EcsStartup>().FromNewComponentOnNewGameObject().AsSingle();
		}
	}

	public class PauseDetectorFactory : IFactory<PauseDetector>
	{
		public PauseDetector Create()
		{
			GameObject gameObject = new(nameof(PauseDetector));
			Object.DontDestroyOnLoad(gameObject);
			return gameObject.AddComponent<PauseDetector>();
		}
	}

	public class SystemFactory
	{
		private readonly DiContainer _container;
		private Dictionary<System.Type, IEcsSystem> _cachedSystems;

		public SystemFactory(DiContainer container)
		{
			_container = container;
			_cachedSystems = new Dictionary<Type, IEcsSystem>(32);
		}

		public T Create<T>() where T : IEcsSystem
		{
			if (_cachedSystems.TryGetValue(typeof(T), out IEcsSystem system)) return (T) system;

			T instance = _container.Instantiate<T>();
			_cachedSystems.Add(typeof(T), instance);
			return instance;
		}
	}
}