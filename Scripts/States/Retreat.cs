using Godot;

// В углу арены враг может оказаться заперт. Таймер гарантирует выход.
public sealed class Retreat : State<Enemy>
{
    private float _elapsed;
    public override void Enter()
    {
        _elapsed = 0;
        Actor.ShowStatus("Отступление", Colors.Plum);
    }

    public override void Process(float delta)
    {
        _elapsed += delta;
        if (Actor.Distance >= Actor.SafeRange || _elapsed >= Actor.RetreatTimeout)
            Machine.ChangeState<Recover>();
        else
            Actor.Walk(Actor.GlobalPosition - Actor.Target.GlobalPosition);
    }

    public override void Exit() => Actor.Velocity = Vector3.Zero;
}
