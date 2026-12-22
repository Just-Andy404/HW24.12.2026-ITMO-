using Godot;

// Concrete builder: supplies the parameters of a dragon.
public partial class DragonBuilder : EnemyBuilder
{
    [Export] public int Hp { get; set; } = 200;
    [Export] public int Damage { get; set; } = 40;
    [Export] public float Speed { get; set; } = 2.5f;
    [Export] public Texture2D Sprite { get; set; }

    public override void BuildHp() => _product.Hp = Hp;
    public override void BuildDamage() => _product.Damage = Damage;
    public override void BuildSpeed() => _product.Speed = Speed;
    public override void BuildSprite()
    {
        _product.Sprite = Sprite;
    }
}
