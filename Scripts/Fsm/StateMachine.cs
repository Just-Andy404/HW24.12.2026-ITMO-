using System;
using System.Collections.Generic;

// Контекст не зависит от Godot и не выбирает переходы за состояния.
public sealed class StateMachine<T>
{
    private readonly Dictionary<Type, State<T>> _states = new();
    public State<T> Current { get; private set; }

    public StateMachine(T actor, State<T> initial, params State<T>[] others)
    {
        Register(actor, initial);
        foreach (var state in others)
            Register(actor, state);
        Current = initial;
        Current.Enter();
    }

    private void Register(T actor, State<T> state)
    {
        _states.Add(state.GetType(), state);
        state.Bind(actor, this);
    }

    public void Process(float delta) => Current.Process(delta);

    // Один экземпляр каждого состояния на машину. Повторный вход не сбрасывает таймер.
    public void ChangeState<TNext>() where TNext : State<T>
    {
        var next = _states[typeof(TNext)];
        if (next == Current) return;
        Current.Exit();
        Current = next;
        Current.Enter();
    }
}
