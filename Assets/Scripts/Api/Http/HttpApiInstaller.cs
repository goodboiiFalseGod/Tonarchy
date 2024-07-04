using System.Collections.Generic;
using Tonarchy.MiniGame.Api.Http.DTO;
using Zenject;

namespace Tonarchy.MiniGame.Api.Http
{
	public class HttpApiInstaller : Installer<HttpApiInstaller>
	{
		public override void InstallBindings()
		{
			Container.Bind<HeroesRequests>().AsSingle();
			Container.Bind<MapRequests>().AsSingle();
			Container.Bind<UserRequests>().AsSingle();
			Container.Bind<BalanceRequests>().AsSingle();
            Container.Bind<HeroesContainer>().AsSingle();
		}        
    }

    //Temporary solution until DI/HttpRequest conflict resolved
    public class HeroesContainer
    {
        private List<HeroDTO> _heroes;

        public List<HeroDTO> Heroes => _heroes;

        public HeroesContainer(List<HeroDTO> heroes)
        {
            _heroes = heroes;
        }

        public HeroesContainer()
        {
            _heroes = new List<HeroDTO>();

            for (int i = 0; i < 4; i++)
            {
                _heroes.Add(new HeroDTO());
                _heroes[i].Id = "Test" + i.ToString();
                _heroes[i].Name = "TestName" + i.ToString();
                _heroes[i].Resources = new ResourcesDTO();
                _heroes[i].Resources.Enlightenment = i;
                _heroes[i].Resources.Protection = i * i;
                _heroes[i].Resources.Vivacity = i * i * i;
            }
        }
    }
}