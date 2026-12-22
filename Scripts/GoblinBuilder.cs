using Godot;

// Concrete builder: supplies the parameters of a goblin.
public partial class GoblinBuilder : EnemyBuilder
{
    [Export] public int Hp { get; set; } = 30;
    [Export] public int Damage { get; set; } = 10;
    [Export] public float Speed { get; set; } = 3.5f;
    [Export] public Texture2D Sprite { get; set; }

    public override void BuildHp() => _product.Hp = Hp;
    public override void BuildDamage() => _product.Damage = Damage;
    public override void BuildSpeed() => _product.Speed = Speed;
    public override void BuildSprite()
    {
        _product.Sprite = Sprite;
    }
}
