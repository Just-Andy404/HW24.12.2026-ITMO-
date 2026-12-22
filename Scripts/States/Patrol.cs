using Godot;

// Маршрут привязан к начальной точке, даже после погони.
public sealed class Patrol : State<Enemy>
{
    private Vector3 _waypoint;
    public override void Enter()
    {
        Actor.ShowStatus("Патруль", Colors.Aquamarine);
        _waypoint = Actor.Home + Vector3.Right * Actor.PatrolRadius;
    }

    public override void Process(float delta)
    {
        if (Actor.Distance <= Actor.SightRange)
        {
            Machine.ChangeState<Chase>();
            return;
        }
        var offset = _waypoint - Actor.GlobalPosition;
        if (offset.Length() <= Actor.Data.Speed * Actor.PatrolSpeedFactor * delta)
            _waypoint = Actor.Home * 2 - _waypoint;
        Actor.Walk(_waypoint - Actor.GlobalPosition, Actor.PatrolSpeedFactor);
    }

    public override void Exit() => Actor.Velocity = Vector3.Zero;
}
