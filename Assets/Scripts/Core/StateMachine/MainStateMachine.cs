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

		private StateMachine<IStateMachineClient, StateTrigger> _machine;

		public MainStateMachine(
			StateRequester stateRequester,
			IInitialState initialState,
			IMainState mainState
		)
		{
			_stateRequester = stateRequester;
			_initialState = initialState;
			_mainState = mainState;
		}
		
		public void Initialize()
		{
			_stateRequester.OnRequestNewState += ChangeState;
			_machine = new StateMachine<IStateMachineClient, StateTrigger>(_initialState);

			ConfigureTransitions();
			ConfigureStates();
		}

		public void ChangeState(object sender, StateTrigger stateTrigger)
		{
			_machine.Fire(stateTrigger);
		}

		private void ConfigureTransitions()
		{
			_machine.Configure(_initialState)
				.Permit(StateTrigger.Main, _mainState);
		}
		
		private void ConfigureStates()
		{
			ConfigureState(_mainState);
		}
		
		private void ConfigureState(IStateMachineClient client)
		{
			_machine.Configure(client)
				.OnEntry(client.OnStateEntered)
				.OnExit(client.OnStateExit);
		}
	}
}