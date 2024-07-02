using Tonarchy.MiniGame.Core.StateMachine.Infrastructure;

namespace Tonarchy.MiniGame.Core.StateMachine.States
{
	public class HexagonDataState : IHexagonDataState
	{
		private HexagonDataUIView _uiView;

		public HexagonDataState(HexagonDataUIView uiView)
		{
			_uiView = uiView;
		}

		public void OnStateEntered()
		{
			_uiView.HeroesWindow.gameObject.SetActive(true);
			_uiView.IncomeWindow.gameObject.SetActive(true);
		}

		public void OnStateExit()
		{
            _uiView.HeroesWindow.gameObject.SetActive(false);
            _uiView.IncomeWindow.gameObject.SetActive(false);
        }
	}
}