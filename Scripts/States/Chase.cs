using Godot;

// Разные радиусы обнаружения и потери цели исключают дрожание на границе.
public sealed class Chase : State<Enemy>
{
    public override void Enter() => Actor.ShowStatus("Погоня", Colors.Gold);

    public override void Process(float delta)
    {
        if (Actor.IsCritical) Machine.ChangeState<Retreat>();
        else if (Actor.Distance > Actor.LoseRange) Machine.ChangeState<Patrol>();
        else if (Actor.Distance <= Actor.AttackRange) Machine.ChangeState<Attack>();
        else Actor.Walk(Actor.Target.GlobalPosition - Actor.GlobalPosition);
    }

    public override void Exit() => Actor.Velocity = Vector3.Zero;
}
