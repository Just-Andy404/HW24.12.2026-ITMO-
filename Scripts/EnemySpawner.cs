using Godot;
using System.Linq;

// Директор Builder создаёт одного выбранного врага для демонстрации FSM.
public partial class EnemySpawner : Node3D
{
    [Export] public PackedScene EnemyScene { get; set; }
    [Export] public Player Player { get; set; }
    private EnemyBuilder[] _builders;
    public Enemy Active { get; private set; }

    public override void _Ready()
    {
        _builders = GetChildren().OfType<EnemyBuilder>().ToArray();
        Spawn(0);
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;
        int index = (int)key.Keycode - (int)Key.Key1;
        if (index >= 0 && index < _builders.Length) Spawn(index);
    }

    private void Spawn(int index)
    {
        if (Active != null)
        {
            RemoveChild(Active);
            Active.QueueFree();
        }
        Player.ResetPlayer();
        Active = EnemyScene.Instantiate<Enemy>();
        Active.Target = Player;
        Construct(_builders[index]).ApplyTo(Active);
        AddChild(Active);
        Player.Opponent = Active;
    }

    // The construction sequence is identical for every builder.
    public EnemyData Construct(EnemyBuilder builder)
    {
        builder.Reset();
        builder.BuildHp();
        builder.BuildDamage();
        builder.BuildSpeed();
        builder.BuildSprite();
        return builder.GetResult();
    }
}
