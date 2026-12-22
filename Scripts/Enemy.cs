using Godot;

// Хранит данные одного NPC и предоставляет состояниям операции движения и боя.
public partial class Enemy : CharacterBody3D
{
    [Export] public EnemyData Data { get; set; }
    [ExportGroup("Perception")]
    [Export] public float SightRange { get; set; } = 5;
    [Export] public float LoseRange { get; set; } = 7;
    [Export] public float PatrolRadius { get; set; } = 2;
    [Export] public float PatrolSpeedFactor { get; set; } = 0.5f;
    [ExportGroup("Combat")]
    [Export] public float AttackRange { get; set; } = 1.65f;
    [Export] public float AttackInterval { get; set; } = 1;
    [Export(PropertyHint.Range, "0.05,0.9,0.05")] public float CriticalRatio { get; set; } = 0.3f;
    [Export] public float SafeRange { get; set; } = 6;
    [Export] public float RetreatTimeout { get; set; } = 3;
    [Export] public float RecoverySeconds { get; set; } = 4;

    public Player Target { get; set; }
    public StateMachine<Enemy> Brain { get; private set; }
    public Vector3 Home { get; private set; }
    public float Health { get; private set; }
    public float Distance => GlobalPosition.DistanceTo(Target.GlobalPosition);
    public bool IsCritical => Health <= Data.Hp * CriticalRatio;
    private Label3D _label;
    private Sprite3D _sprite;
    private string _status;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite3D>("Sprite3D");
        _label = GetNode<Label3D>("Status");
        Home = GlobalPosition;
        Health = Data.Hp;
        Brain = new StateMachine<Enemy>(this, new Patrol(), new Chase(), new Attack(),
            new Retreat(), new Recover());
    }

    public override void _PhysicsProcess(double delta)
    {
        Brain.Process((float)delta);
        _label.Text = $"{_status}  •  {Mathf.CeilToInt(Health)}/{Data.Hp}";
    }

    public void ShowStatus(string title, Color color)
    {
        _status = title;
        _label.Modulate = color;
        _sprite.Modulate = Colors.White.Lerp(color, 0.42f);
        GD.Print($"{Name} → {title}");
    }

    public void Walk(Vector3 direction, float factor = 1)
    {
        Velocity = direction.Normalized() * Data.Speed * factor;
        if (!Mathf.IsZeroApprox(direction.X)) _sprite.FlipH = direction.X < 0;
        MoveAndSlide();
        GlobalPosition = Target.Arena.ClampPosition(GlobalPosition);
    }

    // Учебный бой без смерти NPC, чтобы цикл можно было повторять.
    private bool _shielded;
    public void SetShield(bool enabled) => _shielded = enabled;
    public void TakeDamage(float amount)
    {
        if (!_shielded) Health = Mathf.Max(1, Health - amount);
    }
    public void Heal(float delta) =>
        Health = Mathf.Min(Data.Hp, Health + Data.Hp * delta / RecoverySeconds);
}
