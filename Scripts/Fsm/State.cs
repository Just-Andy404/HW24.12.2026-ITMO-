// Общее поведение состояния. T — тип управляемой сущности.
public abstract class State<T>
{
    protected T Actor { get; private set; }
    protected StateMachine<T> Machine { get; private set; }

    internal void Bind(T actor, StateMachine<T> machine)
    {
        Actor = actor;
        Machine = machine;
    }

    public abstract void Enter();
    public abstract void Process(float delta);
    public abstract void Exit();
}
