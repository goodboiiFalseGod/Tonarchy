using Stateless;
using Tonarchy.MiniGame.Core.StateMachine.Infrastructure;
using Zenject;

namespace Tonarchy.MiniGame.Core.StateMachine
{
	public class MainStateMachine : IMainStateMachine, IInitializable
	{
		private readonly StateRequester _stateRequester;
		private readonly IInitialState _initialState;
		private readonly IMainState _mainState;
		private readonly ILoadingState _loadingState;
		private readonly IHexagonDataState _hexagonDataState;

		private StateMachine<IStateMachineClient, StateTrigger> _machine;

		public MainStateMachine(
			StateRequester stateRequester,
			IInitialState initialState,
			ILoadingState loadingState,
			IMainState mainState,
			IHexagonDataState hexagonDataState
		)
		{
			_stateRequester = stateRequester;
			_initialState = initialState;
			_loadingState = loadingState;
			_mainState = mainState;
			_hexagonDataState = hexagonDataState;
		}
		
		public void Initialize()
		{
			_stateRequester.OnRequestNewState += ChangeState;
			_machine = new StateMachine<IStateMachineClient, StateTrigger>(_initialState);

			ConfigureTransitions();
			ConfigureStates();
			_machine.Fire(StateTrigger.Loading);
		}

		public void ChangeState(object sender, StateTrigger stateTrigger)
		{
			_machine.Fire(stateTrigger);
		}

		private void ConfigureTransitions()
		{
			_machine.Configure(_initialState)
				.Permit(StateTrigger.Loading, _loadingState);
			
			_machine.Configure(_loadingState)
				.Permit(StateTrigger.Main, _mainState);
			
			_machine.Configure(_mainState)
				.Permit(StateTrigger.HexagonData, _hexagonDataState);

			_machine.Configure(_hexagonDataState)
				.SubstateOf(_mainState)
				.Permit(StateTrigger.Main, _mainState);

		}

		private void ConfigureStates()
		{
			ConfigureState(_initialState);
			ConfigureState(_loadingState);
			ConfigureState(_mainState);
			ConfigureState(_hexagonDataState);
		}
		
		private void ConfigureState(IStateMachineClient client)
		{
			_machine.Configure(client)
				.OnEntry(client.OnStateEntered)
				.OnExit(client.OnStateExit);
		}
	}
}