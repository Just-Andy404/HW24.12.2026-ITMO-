using Godot;

// Abstract builder: defines the common construction steps.
public abstract partial class EnemyBuilder : Node
{
    protected EnemyData _product = new EnemyData();

    public void Reset()
    {
        _product = new EnemyData();
    }

    public abstract void BuildHp();
    public abstract void BuildDamage();
    public abstract void BuildSpeed();
    public abstract void BuildSprite();

    public EnemyData GetResult()
    {
        return _product;
    }
}
