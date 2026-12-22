using Godot;

// Первый удар после замаха. Выход из зоны отменяет подготовленный удар.
public sealed class Attack : State<Enemy>
{
    private float _remaining;
    public override void Enter()
    {
        Actor.ShowStatus("Атака", Colors.Salmon);
        _remaining = Actor.AttackInterval;
    }

    public override void Process(float delta)
    {
        if (Actor.IsCritical) Machine.ChangeState<Retreat>();
        else if (Actor.Distance > Actor.AttackRange) Machine.ChangeState<Chase>();
        else if ((_remaining -= delta) <= 0)
        {
            Actor.Target.TakeDamage(Actor.Data.Damage);
            _remaining = Actor.AttackInterval;
        }
    }

    public override void Exit() => _remaining = 0;
}
