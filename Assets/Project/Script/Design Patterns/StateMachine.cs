public class StateMachine<T>
{
    public IState<T> CurrentState { get; private set; }

    public void ChangeState(IState<T> newState, T owner)
    {
        CurrentState?.OnExit(owner);

        CurrentState = newState;

        CurrentState?.OnStart(owner);
    }

    public void Update(T owner)
    {
        CurrentState?.OnExecute(owner);
    }
}
