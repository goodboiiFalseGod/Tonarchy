using UnityEngine;
using Zenject;

namespace Tonarchy.MiniGame.Core.ECS
{
	public class EcsInstaller : Installer<EcsInstaller>
	{
		public override void InstallBindings()
		{
			Container.Bind<PauseDetector>().FromFactory<PauseDetectorFactory>();
			Container.BindInterfacesTo<EcsStartup>().AsSingle();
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
}