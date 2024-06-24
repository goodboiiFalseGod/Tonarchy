namespace Tonarchy.MiniGame.Core.StateMachine.Infrastructure
{
	public interface IStateMachineClient
	{
		void OnStateEntered();
		void OnStateExit();
	}
}