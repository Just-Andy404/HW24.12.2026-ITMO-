using Godot;

// Concrete builder: supplies the parameters of a skeleton.
public partial class SkeletonBuilder : EnemyBuilder
{
    [Export] public int Hp { get; set; } = 60;
    [Export] public int Damage { get; set; } = 15;
    [Export] public float Speed { get; set; } = 3.0f;
    [Export] public Texture2D Sprite { get; set; }

    public override void BuildHp() => _product.Hp = Hp;
    public override void BuildDamage() => _product.Damage = Damage;
    public override void BuildSpeed() => _product.Speed = Speed;
    public override void BuildSprite()
    {
        _product.Sprite = Sprite;
    }
}
