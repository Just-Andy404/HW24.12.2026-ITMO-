using Godot;

// Product: contains the parameters of a single enemy.
[GlobalClass]
public partial class EnemyData : Resource
{
    [Export] public int Hp { get; set; }
    [Export] public int Damage { get; set; }
    [Export] public float Speed { get; set; }
    [Export] public Texture2D Sprite { get; set; }

    public void ApplyTo(Enemy enemy)
    {
        enemy.Data = this;
        enemy.GetNode<Sprite3D>("Sprite3D").Texture = Sprite;
    }
}
