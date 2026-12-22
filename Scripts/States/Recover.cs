using Godot;

// Защита во время лечения позволяет завершить цикл даже под ударами.
public sealed class Recover : State<Enemy>
{
    public override void Enter()
    {
        Actor.ShowStatus("Лечение", Colors.LightGreen);
        Actor.SetShield(true);
    }

    public override void Process(float delta)
    {
        Actor.Heal(delta);
        if (Actor.Health < Actor.Data.Hp) return;
        if (Actor.Distance <= Actor.AttackRange) Machine.ChangeState<Attack>();
        else if (Actor.Distance <= Actor.SightRange) Machine.ChangeState<Chase>();
        else Machine.ChangeState<Patrol>();
    }

    public override void Exit() => Actor.SetShield(false);
}
