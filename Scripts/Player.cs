using Godot;

// Управляемая цель. Удар снимает долю максимального здоровья любого типа NPC.
public partial class Player : CharacterBody3D
{
    [Export] public float Speed { get; set; } = 5;
    [Export] public int MaxHp { get; set; } = 100;
    [Export] public float HitRange { get; set; } = 3;
    [Export] public float HitRatio { get; set; } = 0.4f;
    [Export] public Arena Arena { get; set; }
    public Enemy Opponent { get; set; }
    private Vector3 _start;
    public int Hp { get; private set; }
    [Export] public Label HealthLabel { get; set; }

    public override void _Ready()
    {
        _start = GlobalPosition;
        ResetPlayer();
    }

    public void ResetPlayer()
    {
        GlobalPosition = _start;
        Hp = MaxHp;
        UpdateLabel();
    }

    private void UpdateLabel() => HealthLabel.Text = $"Игрок  •  {Hp}/{MaxHp}";

    public void TakeDamage(int damage)
    {
        Hp -= damage;
        if (Hp <= 0) ResetPlayer();
        else UpdateLabel();
    }

    private static int Down(Key key) => Input.IsPhysicalKeyPressed(key) ? 1 : 0;

    public override void _PhysicsProcess(double delta)
    {
        var direction = new Vector3(Down(Key.D) - Down(Key.A), 0, Down(Key.S) - Down(Key.W));
        Velocity = direction.Normalized() * Speed;
        MoveAndSlide();
        GlobalPosition = Arena.ClampPosition(GlobalPosition);
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;
        if (key.PhysicalKeycode == Key.R) GetTree().ReloadCurrentScene();
        if (key.Keycode == Key.Space && Opponent.Distance <= HitRange)
            Opponent.TakeDamage(Opponent.Data.Hp * HitRatio);
    }
}
