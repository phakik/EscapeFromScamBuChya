
public interface IState<T>
{
    void OnStart(T owner);
    void OnExecute(T owner);
    void OnExit(T owner);
}
