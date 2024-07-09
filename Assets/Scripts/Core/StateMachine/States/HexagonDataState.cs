using Tonarchy.MiniGame.Core.StateMachine.Infrastructure;
using Tonarchy.MiniGame.UI;

namespace Tonarchy.MiniGame.Core.StateMachine.States
{
	public class HexagonDataState : IHexagonDataState
	{
		private HeroesWindow _heroesWindow;
		private IncomeWindow _incomeWindow;

		public HexagonDataState(HeroesWindow heroesWindow, IncomeWindow incomeWindow)
		{
			_incomeWindow = incomeWindow;
			_heroesWindow = heroesWindow;
		}

		public void OnStateEntered()
		{
			_heroesWindow.gameObject.SetActive(true);
			_incomeWindow.gameObject.SetActive(true);
		}

		public void OnStateExit()
		{
			_heroesWindow.gameObject.SetActive(false);
            _incomeWindow.gameObject.SetActive(false);
        }
	}
}