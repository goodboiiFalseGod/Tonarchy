using System.Collections.Generic;
using Tonarchy.MiniGame.Api.Http.DTO;
using Zenject;

namespace Tonarchy.MiniGame.Api.Http
{
    public class HttpApiInstaller : Installer<HttpApiInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<GameSaveRequests>().AsSingle();
            Container.Bind<UserRequests>().AsSingle();
        }
    }
}
